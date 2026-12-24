using Cozmos.Library.Vision;
using System.Security.Cryptography;

namespace Cozmos.Tests
{
    [TestClass]
    public class VisionTests
    {
        [TestMethod]
        public void BuildsTheSameJpegAsPyCozmo()
        {
            byte[] data = { 0x12, 0xFF, 0x34, 0xFF, 0xFF, 0x56, 0xFF, 0xFF };
            byte[] jpeg = CameraJpeg.Build(data, 160, 240);

            Assert.HasCount(345, jpeg);
            Assert.AreEqual(
                "fd7ff354954722bcdbbe5646f1abbfde569782ef64f94acfb7efe3ae501f1505",
                Convert.ToHexString(SHA256.HashData(jpeg)).ToLowerInvariant());
        }

        [TestMethod]
        public void PutsChunksTogether()
        {
            ImageAssembler assembler = new ImageAssembler();
            Assert.IsNull(assembler.AddChunk(Chunk(7, 0, 1, 2)));
            Assert.IsNull(assembler.AddChunk(Chunk(7, 1, 3)));
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3, 4 }, assembler.AddChunk(Chunk(7, 2, 4)));
        }

        [TestMethod]
        public void DropsAPictureWithAMissingChunk()
        {
            ImageAssembler assembler = new ImageAssembler();
            Assert.IsNull(assembler.AddChunk(Chunk(7, 0, 1)));
            Assert.IsNull(assembler.AddChunk(Chunk(7, 2, 3)));
            Assert.IsNull(assembler.AddChunk(Chunk(8, 1, 9)));

            // The next whole picture is fine.
            Assert.IsNull(assembler.AddChunk(Chunk(9, 0, 5)));
            Assert.IsNull(assembler.AddChunk(Chunk(9, 1, 6)));
            CollectionAssert.AreEqual(new byte[] { 5, 6, 7 }, assembler.AddChunk(Chunk(9, 2, 7)));
        }

        [TestMethod]
        public void BrightnessSettlesInDarkAndBrightRooms()
        {
            foreach (float roomLight in new[] { 0.5f, 2, 20, 200 })
            {
                AutoBrightness settings = new AutoBrightness();
                float brightness = 0;
                int changes = 0;
                for (int i = 0; i < 40; i++)
                {
                    brightness = Math.Min(255, roomLight * settings.Gain * settings.ExposureMs);
                    changes += settings.Update(brightness, TimeSpan.FromSeconds(i + 1)) ? 1 : 0;
                }
                Assert.AreEqual(90, brightness, 15, $"room light {roomLight}");
                Assert.IsLessThan(12, changes);
            }
        }

        [TestMethod]
        public void BrightnessStopsAtItsLimits()
        {
            AutoBrightness settings = new AutoBrightness();
            for (int i = 0; i < 20; i++)
            {
                settings.Update(0, TimeSpan.FromSeconds(i + 1));
            }
            Assert.AreEqual(66, settings.ExposureMs);
            Assert.AreEqual(3.9f, settings.Gain, 0.001f);
            Assert.IsFalse(settings.Update(0, TimeSpan.FromSeconds(100)));
        }

        [TestMethod]
        public void HeadlightIsOnlyOnInTheDark()
        {
            // How much light there is in the room, and how much of his own comes back from what he looks at.
            Assert.AreEqual("", CountSwitches(20, 1));
            Assert.AreEqual("", CountSwitches(1, 1));
            Assert.AreEqual("on ", CountSwitches(0, 0.25f));
            Assert.AreEqual("on ", CountSwitches(0, 0));
            Assert.AreEqual("on off ", CountSwitches(0, 0.25f, 20));

            // Something very close reflects so much that it looks like daylight. Then he only tries now and then.
            Assert.IsLessThanOrEqualTo(12, CountSwitches(0, 20).Split(' ').Length);
        }

        /// <summary>Runs for a minute, and then another one if the light in the room changes.</summary>
        private static string CountSwitches(float roomLight, float ownLight, float? newRoomLight = null)
        {
            AutoBrightness settings = new AutoBrightness();
            Headlight headlight = new Headlight();
            string switches = "";
            for (int i = 0; i < (newRoomLight == null ? 600 : 1200); i++)
            {
                float light = (i < 600 ? roomLight : newRoomLight!.Value) + (headlight.IsOn ? ownLight : 0);
                float brightness = Math.Min(255, 10 + light * settings.Gain * settings.ExposureMs);
                TimeSpan now = TimeSpan.FromSeconds(i / 10.0);
                if (headlight.Update(brightness, settings.LightLevel, now))
                {
                    switches += headlight.IsOn ? "on " : "off ";
                }
                settings.Update(brightness, now);
            }
            return switches;
        }

        private static byte[] Chunk(uint imageId, byte chunk, params byte[] data)
        {
            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(0u);
            writer.Write(imageId);
            writer.Write(0u);
            writer.Write((byte)9);
            writer.Write((byte)4);
            writer.Write((byte)3);  // three chunks in each picture
            writer.Write(chunk);
            writer.Write((ushort)0);
            writer.Write((ushort)data.Length);
            writer.Write(data);
            return stream.ToArray();
        }
    }
}
