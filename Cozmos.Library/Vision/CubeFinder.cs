using System.Numerics;
using OpenCvSharp;

namespace Cozmos.Library.Vision
{
    /// <summary>
    /// Finds Cozmo's cubes in a photo by the markers printed on them. A marker is a thick black
    /// square with a symbol inside, so this looks for dark shapes with four corners, straightens
    /// each one, and compares it with the known symbols.
    /// </summary>
    public static class CubeFinder
    {
        /// <summary>The outside of the black square.</summary>
        private const float MarkerSizeMm = 26.5f;

        /// <summary>Making the photo larger first helps with small markers.</summary>
        private const int Enlarge = 3;

        /// <summary>
        /// The corners of a marker are round, so the corners that are found lie too far inside. This
        /// moves them out to where the straight edges would meet.
        /// </summary>
        private const float CornerCorrection = 1.09f;

        /// <summary>
        /// Where the marker is in the photo when he holds a cube with his arm and head at the two values
        /// below. The bottom is hidden behind his arm and below the photo, but the symbol is not.
        /// </summary>
        private static readonly Point2f[] HeldCorners = { new(27, 46), new(305, 8), new(314, 295), new(57, 270) };
        public const float HeldArmMm = 50;
        public const float HeldHeadDegrees = -12;

        /// <summary>The cube can sit a little to the side in his arm. In pixels.</summary>
        private const int MaxHeldShift = 40;

        /// <summary>In pixels of the photo. The symbol cannot be told apart in anything smaller.</summary>
        private const float MinMarkerSize = 12;

        /// <param name="jpeg">A photo from his camera.</param>
        /// <param name="tiltDegrees">How far his head looked up when he took it.</param>
        /// <returns>The best match for each cube, nearest first.</returns>
        public static List<SeenCube> Find(byte[] jpeg, float tiltDegrees)
        {
            using Mat photo = Cv2.ImDecode(jpeg, ImreadModes.Grayscale);
            using Mat large = new Mat();
            Cv2.Resize(photo, large, new Size(), Enlarge, Enlarge, InterpolationFlags.Cubic);

            List<SeenCube> seen = new List<SeenCube>();
            foreach (Point2f[] corners in FindSquares(large))
            {
                using Mat straight = Straighten(large, corners);
                CubeMatch? match = CubeMarkers.Recognize(straight);
                if (match != null)
                {
                    seen.Add(Locate(match, corners, tiltDegrees));
                }
            }

            return seen
                .GroupBy(cube => cube.Cube)
                .Select(same => same.MaxBy(cube => cube.Score)!)
                .OrderBy(cube => cube.DistanceMm)
                .ToList();
        }

        /// <summary>
        /// Returns the cube that he holds, or null if his arm is empty. This only works in a photo that
        /// was taken with his arm at HeldArmMm and his head at HeldHeadDegrees.
        /// </summary>
        public static CubeMatch? FindHeld(byte[] jpeg)
        {
            using Mat photo = Cv2.ImDecode(jpeg, ImreadModes.Grayscale);
            CubeMatch? best = null;
            for (int right = -MaxHeldShift; right <= MaxHeldShift; right += 10)
            {
                for (int down = -MaxHeldShift; down <= MaxHeldShift; down += 10)
                {
                    Point2f[] corners = HeldCorners.Select(corner => corner + new Point2f(right, down)).ToArray();
                    using Mat straight = Straighten(photo, corners);
                    CubeMatch? match = CubeMarkers.Recognize(straight);
                    if (match != null && match.Score > (best?.Score ?? 0))
                    {
                        best = match;
                    }
                }
            }
            return best;
        }

        /// <summary>Returns the corners of everything that could be a marker, clockwise from the top left.</summary>
        private static List<Point2f[]> FindSquares(Mat picture)
        {
            List<Point2f[]> squares = new List<Point2f[]>();

            // Dark is judged against the surroundings, because the light is never even. How far to
            // look around depends on the size of the marker, so this tries a few.
            foreach (int surroundings in new[] { 31, 75, 151 })
            {
                using Mat dark = new Mat();
                Cv2.AdaptiveThreshold(
                    picture, dark, 255, AdaptiveThresholdTypes.MeanC, ThresholdTypes.BinaryInv, surroundings, 7);
                Cv2.FindContours(
                    dark, out Point[][] outlines, out _, RetrievalModes.List, ContourApproximationModes.ApproxNone);

                foreach (Point[] outline in outlines)
                {
                    // His photos show the rounded corners as well, so the outline is simplified a lot.
                    Point[] corners = Cv2.ApproxPolyDP(outline, 0.05 * Cv2.ArcLength(outline, true), true);
                    if (corners.Length == 4 && Cv2.IsContourConvex(corners) && HasMarkerShape(corners))
                    {
                        squares.Add(SortCorners(corners));
                    }
                }
            }
            return squares;
        }

        private static bool HasMarkerShape(Point[] corners)
        {
            Rect box = Cv2.BoundingRect(corners);
            bool isLargeEnough = box.Height >= MinMarkerSize * Enlarge;

            // A marker that is turned away looks narrower, but never much wider than high.
            float shape = (float)box.Width / box.Height;
            return isLargeEnough && shape > 0.4f && shape < 1.6f;
        }

        private static Point2f[] SortCorners(Point[] corners)
        {
            Point[] fromTop = corners.OrderBy(corner => corner.Y).ToArray();
            Point[] top = fromTop.Take(2).OrderBy(corner => corner.X).ToArray();
            Point[] bottom = fromTop.Skip(2).OrderBy(corner => corner.X).ToArray();
            Point[] sorted = { top[0], top[1], bottom[1], bottom[0] };

            float middleX = (float)sorted.Average(corner => corner.X);
            float middleY = (float)sorted.Average(corner => corner.Y);
            return sorted
                .Select(corner => new Point2f(
                    middleX + (corner.X - middleX) * CornerCorrection,
                    middleY + (corner.Y - middleY) * CornerCorrection))
                .ToArray();
        }

        /// <summary>Shows the marker as if he were looking straight at it.</summary>
        private static Mat Straighten(Mat picture, Point2f[] corners)
        {
            const int Size = CubeMarkers.PictureSize;
            Point2f[] target = { new(0, 0), new(Size, 0), new(Size, Size), new(0, Size) };
            using Mat change = Cv2.GetPerspectiveTransform(corners, target);
            Mat straight = new Mat();
            Cv2.WarpPerspective(picture, straight, change, new Size(Size, Size), InterpolationFlags.Area);
            return straight;
        }

        /// <summary>
        /// Works out where the marker is. Its left and right edges are upright and always equally
        /// high, so the smaller an edge looks, the further away it is.
        /// </summary>
        private static SeenCube Locate(CubeMatch match, Point2f[] corners, float tiltDegrees)
        {
            Vector2 left = LocateEdge(corners[0], corners[3], tiltDegrees);
            Vector2 right = LocateEdge(corners[1], corners[2], tiltDegrees);
            Vector2 middle = (left + right) / 2;

            // If the right edge is closer than the left one, the marker points to his left.
            float sideAngle = float.RadiansToDegrees(MathF.Atan2(left.X - right.X, left.Y - right.Y));
            return new SeenCube(match.Cube, match.IsUpright, middle.X, middle.Y, sideAngle, match.Score);
        }

        /// <returns>X is how far ahead the edge is, and Y is how far to his left, in millimeters.</returns>
        private static Vector2 LocateEdge(Point2f top, Point2f bottom, float tiltDegrees)
        {
            Vector3 toTop = CameraView.GetDirection(top.X / Enlarge, top.Y / Enlarge, tiltDegrees);
            Vector3 toBottom = CameraView.GetDirection(bottom.X / Enlarge, bottom.Y / Enlarge, tiltDegrees);
            float ahead = MarkerSizeMm / (toTop.Z - toBottom.Z);
            float left = ahead * (toTop.Y + toBottom.Y) / 2;
            return new Vector2(ahead, left);
        }
    }
}
