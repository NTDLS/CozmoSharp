namespace Cozmos.Library
{
    /// <summary>
    /// The numbers behind each speed, in millimeters per second. Reflexes has the last word, so he
    /// never goes faster than its limits.
    /// </summary>
    public static class Speeds
    {
        public static float GetDriveSpeed(Speed speed)
        {
            switch (speed)
            {
                case Speed.Slow: return 50;
                case Speed.Fast: return 150;
                default: return 100;
            }
        }

        /// <summary>For turning on the spot. One track goes forward this fast, and the other one backward.</summary>
        public static float GetTurnSpeed(Speed speed)
        {
            switch (speed)
            {
                case Speed.Slow: return 30;
                case Speed.Fast: return 90;
                default: return 60;
            }
        }
    }
}
