using Cozmos.Library;
using Cozmos.Library.Vision;
using System.Drawing.Imaging;

namespace Cozmos.Tests
{
    /// <summary>A pretend Cozmo turns on slippery ground, so these take no real time.</summary>
    [TestClass]
    public class ScannerTests
    {
        private const float WheelDistance = 46;

        private readonly Reflexes _reflexes;
        private readonly Mover _mover;
        private readonly Scanner _scanner;
        private readonly List<float> _photoHeadings = new List<float>();
        private TimeSpan _now = TimeSpan.FromSeconds(100);
        private (float Left, float Right) _wheels;
        private float _heading = 170;  // close to where the angle jumps from 180 to -180
        private uint _status;
        private SensorState _sensors = null!;
        private Action _duringPhoto = () => { };

        /// <summary>Where the pretend cube is, as a heading. Null if there is none.</summary>
        private float? _cubeHeading;
        private float? _catHeading;

        public ScannerTests()
        {
            _reflexes = new Reflexes((left, right) => _wheels = (left, right), () => _now);
            _mover = new Mover(_reflexes, () => _sensors, Wait);
            _scanner = new Scanner(_mover, TakePhoto, () => _sensors, FindCubes, FindVisitors);
            for (int i = 0; i < 20; i++)
            {
                Wait(30);
            }
        }

        [TestMethod]
        public void LooksToBothSidesAndBackAgain()
        {
            ScanResult result = _scanner.ScanSides();
            Assert.IsTrue(result.IsComplete, result.Message);
            CheckAngles(new[] { 0f, 45, -45 }, _photoHeadings);
            CheckAngles(new[] { 45f, 0, -45 }, result.Photos.Select(photo => photo.HeadingDegrees));
            CheckAngles(new[] { 0f }, new[] { result.FinalHeadingDegrees });
        }

        [TestMethod]
        public void LooksAllAroundAndBackAgain()
        {
            ScanResult result = _scanner.ScanCircle();
            Assert.IsTrue(result.IsComplete, result.Message);
            CheckAngles(new[] { 0f, -45, -90, -135, -180, 135, 90, 45 }, result.Photos.Select(photo => photo.HeadingDegrees));
            CheckAngles(new[] { 0f }, new[] { result.FinalHeadingDegrees });
        }

        [TestMethod]
        public void MakesUpForAPushDuringThePhoto()
        {
            _duringPhoto = () => _heading += 12;
            ScanResult result = _scanner.ScanSides();
            CheckAngles(new[] { 0f }, new[] { result.FinalHeadingDegrees });
        }

        [TestMethod]
        public void KeepsThePhotosWhenSomethingStopsHim()
        {
            _duringPhoto = () => _status = _photoHeadings.Count == 2 ? PretendDriving.Edge : 0;
            ScanResult result = _scanner.ScanSides();
            Assert.IsFalse(result.IsComplete);
            Assert.HasCount(2, result.Photos);
            Assert.Contains("edge detected", result.Message);
        }

        [TestMethod]
        public void CancelAlsoWorksDuringAPhoto()
        {
            _duringPhoto = _scanner.Cancel;
            ScanResult result = _scanner.ScanCircle();
            Assert.IsFalse(result.IsComplete);
            Assert.HasCount(1, result.Photos);
            Assert.Contains("told to stop", result.Message);
        }

        [TestMethod]
        [DataRow(10f)]
        [DataRow(-60f)]
        [DataRow(180f)]
        [DataRow(95f)]
        public void TurnsToFaceACubeAnywhereAroundHim(float angle)
        {
            _cubeHeading = 170 + angle;
            CubeSearchResult result = _scanner.FindCube(null);
            Assert.IsNotNull(result.Cube, result.Message);
            Assert.Contains("straight ahead", result.Message);
            CheckAngles(new[] { angle }, new[] { _sensors.HeadingDegrees });
        }

        [TestMethod]
        [DataRow(Visitor.Cat, 95f)]
        [DataRow(null, -60f)]
        public void TurnsToFaceAVisitor(Visitor? kind, float angle)
        {
            _catHeading = 170 + angle;
            VisitorSearchResult result = _scanner.FindVisitor(kind);
            Assert.IsNotNull(result.Visitor, result.Message);
            Assert.AreEqual("Found a cat, straight ahead", result.Message);
            CheckAngles(new[] { angle }, new[] { _sensors.HeadingDegrees });
        }

        [TestMethod]
        public void OnlyStopsForTheRightVisitor()
        {
            _catHeading = 170;
            VisitorSearchResult result = _scanner.FindVisitor(Visitor.Dog);
            Assert.IsNull(result.Visitor);
            Assert.Contains("did not see a dog", result.Message);
        }

        private List<SeenVisitor> FindVisitors(Photo photo)
        {
            List<SeenVisitor> visitors = new List<SeenVisitor>();
            float left = _catHeading == null ? 180 : MathF.IEEERemainder(_catHeading.Value - photo.HeadingDegrees, 360);
            if (Math.Abs(left) < CameraView.HalfWidthDegrees)
            {
                visitors.Add(new SeenVisitor(Visitor.Cat, 1, new RectangleF(CameraView.GetColumn(left) - 20, 100, 40, 40), 0));
            }
            return visitors;
        }

        [TestMethod]
        public void OnlyStopsForTheRightCube()
        {
            _cubeHeading = 170;
            CubeSearchResult result = _scanner.FindCube(Cube.DeliSlicer);
            Assert.IsNull(result.Cube);
            Assert.Contains("did not see DeliSlicer", result.Message);
            Assert.HasCount(8, _photoHeadings);
            CheckAngles(new[] { 0f }, new[] { _sensors.HeadingDegrees });
        }

        [TestMethod]
        public void SaysSoWhenTheCubeIsGone()
        {
            _cubeHeading = 185;
            _duringPhoto = () => _cubeHeading = _photoHeadings.Count == 2 ? null : _cubeHeading;
            CubeSearchResult result = _scanner.FindCube(null);
            Assert.IsNull(result.Cube);
            Assert.Contains("lost sight", result.Message);
        }

        [TestMethod]
        public void CancelEndsTheSearch()
        {
            _duringPhoto = _scanner.Cancel;
            CubeSearchResult result = _scanner.FindCube(null);
            Assert.IsNull(result.Cube);
            Assert.HasCount(1, _photoHeadings);
            Assert.Contains("told to stop", result.Message);
        }

        [TestMethod]
        public void KnowsWhereThingsAreInAPhoto()
        {
            Assert.AreEqual(160, CameraView.GetColumn(0), 0.01f);
            Assert.AreEqual(0, CameraView.GetColumn(CameraView.HalfWidthDegrees), 0.01f);
            Assert.IsGreaterThan(160, CameraView.GetColumn(-10));  // negative is right

            // Things further away on the floor are higher up, and looking down moves them up too.
            Assert.IsLessThan(CameraView.GetFloorRow(100, 0), CameraView.GetFloorRow(300, 0));
            Assert.IsLessThan(CameraView.GetFloorRow(300, 0), CameraView.GetFloorRow(300, -10));
        }

        [TestMethod]
        [DataRow(1, 320, 270)]
        [DataRow(3, 972, 270)]
        [DataRow(8, 1298, 546)]
        public void PutsThePhotosOnOneSheet(int count, int width, int height)
        {
            List<Photo> photos = Enumerable.Range(0, count).Select(i => new Photo(MakeJpeg(), 170 + i * 45, -10)).ToList();
            byte[] jpeg = PhotoSheet.Draw(photos, 0);
            using Image sheet = Image.FromStream(new MemoryStream(jpeg));
            Assert.AreEqual(new Size(width, height), sheet.Size);
        }

        /// <summary>He never stops exactly where he should, so 4 degrees off is fine.</summary>
        private static void CheckAngles(float[] expectedFromStart, IEnumerable<float> headings)
        {
            float[] actual = headings.ToArray();
            Assert.HasCount(expectedFromStart.Length, actual);
            for (int i = 0; i < actual.Length; i++)
            {
                float error = MathF.IEEERemainder(actual[i] - 170 - expectedFromStart[i], 360);
                Assert.IsLessThan(4, Math.Abs(error), $"number {i} is off by {error:F1} degrees");
            }
        }

        private Photo TakePhoto()
        {
            _photoHeadings.Add(_sensors.HeadingDegrees);
            Photo photo = new Photo(MakeJpeg(), _sensors.HeadingDegrees, 0);
            _duringPhoto();
            Wait(100);
            return photo;
        }

        private List<SeenCube> FindCubes(Photo photo)
        {
            List<SeenCube> cubes = new List<SeenCube>();
            if (_cubeHeading != null)
            {
                float left = MathF.IEEERemainder(_cubeHeading.Value - photo.HeadingDegrees, 360);
                if (Math.Abs(left) < CameraView.HalfWidthDegrees)
                {
                    cubes.Add(MakeCube(left));
                }
            }
            return cubes;
        }

        private static SeenCube MakeCube(float degreesLeft)
        {
            (float sin, float cos) = MathF.SinCos(float.DegreesToRadians(degreesLeft));
            return new SeenCube(Cube.Lamp, true, 200 * cos, 200 * sin, 0, 1);
        }

        private static byte[] MakeJpeg()
        {
            using Bitmap picture = new Bitmap(Camera.Width, Camera.Height);
            using MemoryStream stream = new MemoryStream();
            picture.Save(stream, ImageFormat.Jpeg);
            return stream.ToArray();
        }

        private void Wait(int milliseconds)
        {
            _now += TimeSpan.FromMilliseconds(milliseconds);

            // His tracks slip, and more to one side than to the other.
            float grip = _wheels.Right > _wheels.Left ? 0.9f : 0.6f;
            float turn = (_wheels.Right - _wheels.Left) / WheelDistance * grip * milliseconds / 1000;
            _heading += float.RadiansToDegrees(turn);

            byte[] message = new byte[91];
            BitConverter.GetBytes(float.DegreesToRadians(MathF.IEEERemainder(_heading, 360))).CopyTo(message, 24);
            BitConverter.GetBytes(_status).CopyTo(message, 76);
            _sensors = SensorState.FromBytes(message);
            _reflexes.HandleSensors(_sensors);
            _reflexes.CheckTimeouts();
        }
    }
}
