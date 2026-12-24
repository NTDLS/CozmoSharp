using Cozmos.Library.Vision;

namespace Cozmos.Tests
{
    /// <summary>Tests who he recognizes, and who he takes for a new visitor.</summary>
    [TestClass]
    public class VisitorTests
    {
        private readonly VisitorLog _log = new VisitorLog();

        /// <summary>To test more, add photos of your own visitors to TestData, and a line here with who is in them.</summary>
        [TestMethod]
        [DataRow("LampPhoto.jpg", "")]
        [DataRow("HeldLampPhoto.jpg", "")]
        public void RecognizesVisitors(string file, string expected)
        {
            if (!VisitorModel.IsDownloaded)
            {
                Assert.Inconclusive("Let him wait for a visitor once, to download the model.");
            }

            List<SeenVisitor> visitors = VisitorFinder.Find(File.ReadAllBytes(Path.Combine("TestData", file)), 0);
            Console.WriteLine(string.Join("; ", visitors.Select(visitor => $"{visitor} ({visitor.Score:F2})")));
            Assert.AreEqual(expected, string.Join(" ", visitors.Select(visitor => visitor.Kind)));
        }

        [TestMethod]
        public void KnowsWhereTheFaceIs()
        {
            // The face is in the middle of a level photo, and his camera points down 4 degrees.
            SeenVisitor ahead = new SeenVisitor(Visitor.Person, 1, new RectangleF(110, 100, 100, 100), 0);
            Assert.AreEqual(0, ahead.DegreesLeft, 0.1f);
            Assert.AreEqual(0, ahead.HeadDegrees, 0.1f);
            Assert.AreEqual("a person, straight ahead", ahead.ToString());

            SeenVisitor right = new SeenVisitor(Visitor.Dog, 1, new RectangleF(270, 0, 50, 50), 20);
            Assert.AreEqual("a dog, 28 degrees to the right", right.ToString());
            Assert.IsGreaterThan(30, right.HeadDegrees);
        }

        [TestMethod]
        public void GreetsEverybodyOnlyOnce()
        {
            Assert.AreEqual("", Look(0, Visitor.Cat));  // one look can be wrong
            Assert.AreEqual("Cat", Look(1, Visitor.Cat));
            Assert.AreEqual("", Look(2, Visitor.Cat, Visitor.Person));
            Assert.AreEqual("Person", Look(3, Visitor.Cat, Visitor.Person));
            Assert.AreEqual("", Look(4));
            Assert.AreEqual("", Look(40, Visitor.Cat));  // it only turned around
            Assert.AreEqual("", Look(41, Visitor.Cat));
        }

        [TestMethod]
        public void GreetsAgainAfterALongTime()
        {
            Look(0, Visitor.Cat);
            Look(1, Visitor.Cat);
            Look(2);
            Assert.AreEqual("", Look(70, Visitor.Cat));
            Assert.AreEqual("Cat", Look(71, Visitor.Cat));
        }

        [TestMethod]
        public void WhoIsAlreadyKnownIsNotNew()
        {
            _log.Remember(new List<SeenVisitor> { Make(Visitor.Dog) }, TimeSpan.Zero);
            Assert.AreEqual("", Look(1, Visitor.Dog));
            Assert.AreEqual("", Look(2, Visitor.Dog));
        }

        private string Look(int seconds, params Visitor[] seen)
        {
            return string.Join(" ", _log.Add(seen.Select(Make).ToList(), TimeSpan.FromSeconds(seconds)).Select(visitor => visitor.Kind));
        }

        private static SeenVisitor Make(Visitor kind)
        {
            return new SeenVisitor(kind, 1, new RectangleF(100, 100, 50, 50), 0);
        }
    }
}
