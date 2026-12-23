using Cozmos.Library;
using Cozmos.Library.Face;
using Cozmos.Library.Reactions;

namespace Cozmos.Tests
{
    [TestClass]
    public class ReactionTests
    {
        private readonly List<ReactionStep> _performed = new List<ReactionStep>();
        private readonly ReactionPlayer _player;
        private int _time;
        private bool _isConnected = true;
        private Action _duringWait = () => { };

        public ReactionTests()
        {
            _player = new ReactionPlayer(_performed.Add, step => _isConnected, () => TimeSpan.FromMilliseconds(_time), Wait);
        }

        [TestMethod]
        public void EveryReactionIsShortAndWithinHisLimits()
        {
            foreach (Reaction reaction in Enum.GetValues<Reaction>())
            {
                ReactionStep[] steps = ReactionScripts.Get(reaction);
                float seconds = steps.Sum(step => step.Seconds);
                Assert.IsTrue(seconds > 1 && seconds < 8, $"{reaction} takes {seconds} s");
                foreach (ReactionStep step in steps)
                {
                    Assert.IsTrue(step.Head is null or >= CozmoRobot.MinHeadDegrees and <= CozmoRobot.MaxHeadDegrees, $"{reaction}, head");
                    Assert.IsTrue(step.Arm is null or >= CozmoRobot.MinArmHeightMm and <= CozmoRobot.MaxArmHeightMm, $"{reaction}, arm");
                }
            }
        }

        [TestMethod]
        public void OnlyFallAsleepLeavesHisEyesClosed()
        {
            foreach (Reaction reaction in Enum.GetValues<Reaction>())
            {
                bool? closed = ReactionScripts.Get(reaction).LastOrDefault(step => step.CloseEyes != null)?.CloseEyes;
                Assert.AreEqual(reaction == Reaction.FallAsleep, closed == true, reaction.ToString());
            }
        }

        [TestMethod]
        public void PlaysEveryStepInOrderAndOnTime()
        {
            ReactionStep[] steps = ReactionScripts.Get(Reaction.Nod);
            Assert.IsTrue(_player.Play(steps));
            CollectionAssert.AreEqual(steps, _performed);
            Assert.AreEqual(2000, _time, 80);
        }

        [TestMethod]
        public void CancelEndsItAtOnce()
        {
            _duringWait = () =>
            {
                if (_time >= 700)
                {
                    _player.Cancel();
                }
            };
            Assert.IsFalse(_player.Play(ReactionScripts.Get(Reaction.Nod)));
            Assert.HasCount(2, _performed);
            Assert.AreEqual(700, _time, 20);

            _duringWait = () => { };
            Assert.IsTrue(_player.Play(ReactionScripts.Get(Reaction.Nod)), "The next one must work again.");
        }

        [TestMethod]
        public void LostContactEndsIt()
        {
            _duringWait = () => _isConnected = _time < 500;
            Assert.IsFalse(_player.Play(ReactionScripts.Get(Reaction.Greet)));
        }

        [TestMethod]
        public void EyesCloseStayClosedAndOpenAgain()
        {
            Eyes eyes = new Eyes(new Random(1));
            int open = CountPixels(eyes.DrawNextFrame());
            eyes.AreClosed = true;
            Draw(eyes, 10);
            for (int i = 0; i < 300; i++)
            {
                Assert.IsLessThan(open / 4, CountPixels(eyes.DrawNextFrame()));
            }
            eyes.AreClosed = false;
            Assert.IsTrue(Enumerable.Range(0, 30).Any(i => CountPixels(eyes.DrawNextFrame()) == open));
        }

        [TestMethod]
        public void EyesLookWhereTheyAreToldTo()
        {
            Eyes eyes = new Eyes(new Random(1));
            eyes.LookAt(12, 0);
            Draw(eyes, 20);
            for (int i = 0; i < 300; i++)
            {
                ScreenImage image = eyes.DrawNextFrame();
                Assert.IsFalse(image.GetPixel(37, 16));  // the left eye now starts at 38
                Assert.IsTrue(image.GetPixel(38, 16) || CountPixels(image) < 900);
            }
            eyes.LookAround();
            Assert.IsTrue(Enumerable.Range(0, 300).Any(i => eyes.DrawNextFrame().GetPixel(30, 16)));
        }

        private void Wait(int milliseconds)
        {
            _time += milliseconds;
            _duringWait();
        }

        private static void Draw(Eyes eyes, int frames)
        {
            for (int i = 0; i < frames; i++)
            {
                eyes.DrawNextFrame();
            }
        }

        private static int CountPixels(ScreenImage image)
        {
            int count = 0;
            for (int x = 0; x < ScreenImage.Width; x++)
            {
                for (int y = 0; y < ScreenImage.Height; y++)
                {
                    count += image.GetPixel(x, y) ? 1 : 0;
                }
            }
            return count;
        }
    }
}
