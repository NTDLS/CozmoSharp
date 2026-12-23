using Cozmos.Library;

namespace Cozmos.Tests
{
    /// <summary>The real reflexes, with a pretend clock, pretend sensors and pretend wheels.</summary>
    public class PretendDriving
    {
        public const uint PickedUp = 0x8;
        public const uint Falling = 0x20;
        public const uint Edge = 0x4000;

        private TimeSpan _now = TimeSpan.FromSeconds(100);

        public PretendDriving()
        {
            Reflexes = new Reflexes((left, right) => Wheels = (left, right), () => _now);
        }

        public Reflexes Reflexes { get; }

        public (float Left, float Right) Wheels { get; private set; }

        /// <summary>Gets past the first moments, when he may not drive yet.</summary>
        public void GetReady()
        {
            Sense(0);
            Wait(400);
            Sense(0);
            Reflexes.Stop();
        }

        public void Wait(int milliseconds)
        {
            _now += TimeSpan.FromMilliseconds(milliseconds);
        }

        /// <summary>Sends one sensor reading with these status flags.</summary>
        public void Sense(uint status)
        {
            byte[] message = new byte[91];
            BitConverter.GetBytes(status).CopyTo(message, 76);
            Reflexes.HandleSensors(SensorState.FromBytes(message));
        }
    }
}
