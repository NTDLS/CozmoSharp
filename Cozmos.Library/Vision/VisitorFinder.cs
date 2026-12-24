using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OpenCvSharp;
using System.Drawing;

namespace Cozmos.Library.Vision
{
    /// <summary>
    /// Finds people, cats and dogs in a photo, with a small AI model. It runs on this PC, so no photo is
    /// sent anywhere.
    /// </summary>
    public static class VisitorFinder
    {
        /// <summary>
        /// In photos as bad as his, real visitors mostly got 0.7 to 0.9, and wrong ones up to 0.6.
        /// </summary>
        private const float MinScore = 0.6f;

        /// <summary>Two finds that share more than this part are the same visitor.</summary>
        private const float MaxShared = 0.7f;

        /// <summary>The model wants photos of this size.</summary>
        private const int PhotoSize = 640;

        /// <summary>More would be faster, but would keep the whole PC busy while he guards.</summary>
        private const int Threads = 2;

        /// <summary>The model knows 80 things. These are the numbers of ours.</summary>
        private static readonly Dictionary<Visitor, int> ModelNumbers = new Dictionary<Visitor, int>
        {
            { Visitor.Person, 0 },
            { Visitor.Cat, 15 },
            { Visitor.Dog, 16 }
        };

        private static readonly object _lock = new object();
        private static InferenceSession? _model;

        /// <param name="jpeg">A photo from his camera.</param>
        /// <param name="tiltDegrees">How far his head looked up when he took it.</param>
        /// <returns>Everybody in the photo, the most certain one first.</returns>
        public static List<SeenVisitor> Find(byte[] jpeg, float tiltDegrees)
        {
            NamedOnnxValue input = NamedOnnxValue.CreateFromTensor("pixel_values", ReadPhoto(jpeg));
            using IDisposableReadOnlyCollection<DisposableNamedOnnxValue> output = GetModel().Run(new[] { input });
            Tensor<float> scores = output.Single(value => value.Name == "logits").AsTensor<float>();
            Tensor<float> boxes = output.Single(value => value.Name == "pred_boxes").AsTensor<float>();

            List<SeenVisitor> found = new List<SeenVisitor>();
            for (int i = 0; i < boxes.Dimensions[1]; i++)
            {
                foreach ((Visitor kind, int number) in ModelNumbers)
                {
                    float score = 1 / (1 + MathF.Exp(-scores[0, i, number]));
                    if (score > MinScore)
                    {
                        found.Add(new SeenVisitor(kind, score, ReadBox(boxes, i), tiltDegrees));
                    }
                }
            }
            return RemoveDoubles(found);
        }

        private static InferenceSession GetModel()
        {
            lock (_lock)
            {
                if (_model == null)
                {
                    VisitorModel.DownloadIfMissing();
                    using SessionOptions options = new SessionOptions { IntraOpNumThreads = Threads };
                    options.AddSessionConfigEntry("session.intra_op.allow_spinning", "0");  // rest between two photos
                    try
                    {
                        _model = new InferenceSession(VisitorModel.FilePath, options);
                    }
                    catch (OnnxRuntimeException exception)
                    {
                        throw new CozmoException(
                            $"{VisitorModel.FilePath} does not work. Delete it, and it is downloaded again. {exception.Message}");
                    }
                }
                return _model;
            }
        }

        /// <summary>All red values from 0 to 1, then all green ones, then all blue ones.</summary>
        private static DenseTensor<float> ReadPhoto(byte[] jpeg)
        {
            using Mat photo = Cv2.ImDecode(jpeg, ImreadModes.Color);
            using Mat large = new Mat();
            Cv2.Resize(photo, large, new OpenCvSharp.Size(PhotoSize, PhotoSize));
            large.GetArray(out Vec3b[] pixels);

            float[] values = new float[pixels.Length * 3];
            for (int i = 0; i < pixels.Length; i++)
            {
                values[i] = pixels[i].Item2 / 255f;  // OpenCV has blue first and red last
                values[i + pixels.Length] = pixels[i].Item1 / 255f;
                values[i + pixels.Length * 2] = pixels[i].Item0 / 255f;
            }
            return new DenseTensor<float>(values, new[] { 1, 3, PhotoSize, PhotoSize });
        }

        /// <summary>The model gives the middle and the size, as parts of the photo.</summary>
        private static RectangleF ReadBox(Tensor<float> boxes, int i)
        {
            float width = boxes[0, i, 2] * Camera.Width;
            float height = boxes[0, i, 3] * Camera.Height;
            float left = boxes[0, i, 0] * Camera.Width - width / 2;
            float top = boxes[0, i, 1] * Camera.Height - height / 2;
            return new RectangleF(left, top, width, height);
        }

        private static List<SeenVisitor> RemoveDoubles(List<SeenVisitor> found)
        {
            List<SeenVisitor> visitors = new List<SeenVisitor>();
            foreach (SeenVisitor visitor in found.OrderByDescending(visitor => visitor.Score))
            {
                if (!visitors.Any(better => IsSame(better, visitor)))
                {
                    visitors.Add(visitor);
                }
            }
            return visitors;
        }

        private static bool IsSame(SeenVisitor first, SeenVisitor second)
        {
            float shared = GetSize(RectangleF.Intersect(first.Area, second.Area));
            float smaller = Math.Min(GetSize(first.Area), GetSize(second.Area));
            float both = GetSize(first.Area) + GetSize(second.Area) - shared;

            // The head of a cat is the same cat, but a cat on somebody's lap is not that person.
            return shared / (first.Kind == second.Kind ? smaller : both) > MaxShared;
        }

        private static float GetSize(RectangleF area)
        {
            return area.Width * area.Height;
        }
    }
}
