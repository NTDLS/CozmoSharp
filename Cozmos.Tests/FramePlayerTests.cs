using Cozmos.Library;
using Cozmos.Library.Face;
using Cozmos.Library.Messages;
using Cozmos.Library.Protocol;

namespace Cozmos.Tests
{
    /// <summary>The test plays the part of Cozmo, and reports what he has played.</summary>
    [TestClass]
    public class FramePlayerTests
    {
        private readonly List<Packet> _sent = new List<Packet>();
        private readonly FramePlayer _player;

        public FramePlayerTests()
        {
            _player = new FramePlayer(packet =>
            {
                lock (_sent)
                {
                    _sent.Add(packet);
                }
            }, new Eyes(new Random(1)));
        }

        [TestMethod]
        public void StaysAFewFramesAheadOfCozmo()
        {
            _player.Start();
            Assert.AreEqual(4, CountFramesSoon());
            Report(1);
            Assert.AreEqual(5, CountFramesSoon());
            Report(4);
            Assert.AreEqual(8, CountFramesSoon());
            _player.Stop();
        }

        [TestMethod]
        public void WaitsWhenCozmosMemoryIsFull()
        {
            // He has played three frames, but he still has to free their memory.
            _player.Start();
            Assert.AreEqual(4, CountFramesSoon());
            _player.HandleProgress(3, -7990);
            Assert.AreEqual(4, CountFramesSoon());
            Report(3);
            Assert.AreEqual(7, CountFramesSoon());
            _player.Stop();
        }

        [TestMethod]
        public void GoesOnWhenSomethingWasLost()
        {
            _player.Start();
            Assert.AreEqual(4, CountFramesSoon());
            Assert.IsTrue(SpinWait.SpinUntil(() => CountFrames() > 4, 5000));
            _player.Stop();
        }

        [TestMethod]
        public void OnlyRepeatsAnUnchangedPictureOnceASecond()
        {
            _player.Show(Enumerable.Repeat(new ScreenImage(), 90).ToList());
            _player.Start();
            for (int i = 1; i <= 70; i++)
            {
                SpinWait.SpinUntil(() => CountFrames() >= i + 3, 1000);
                Report(i);
            }
            _player.Stop();
            lock (_sent)
            {
                Assert.AreEqual(3, _sent.Count(packet => packet.Id == MessageId.ShowImage));
            }
        }

        /// <summary>Reports that he has played this many frames.</summary>
        private void Report(int frames)
        {
            int bytes;
            lock (_sent)
            {
                // Every frame starts with sound or silence.
                int soundCount = 0;
                bytes = _sent.TakeWhile(packet => packet.Id == MessageId.ShowImage || ++soundCount <= frames)
                    .Sum(packet => packet.Data.Length + 3);
            }
            _player.HandleProgress(frames, bytes);
        }

        private int CountFramesSoon()
        {
            Thread.Sleep(200);
            return CountFrames();
        }

        private int CountFrames()
        {
            lock (_sent)
            {
                return _sent.Count(packet => packet.Id == MessageId.PlaySilence);
            }
        }
    }
}
