namespace Cozmos.Library
{
    public static class HazardText
    {
        public static string Describe(Hazard hazard)
        {
            switch (hazard)
            {
                case Hazard.Edge: return "edge detected";
                case Hazard.PickedUp: return "picked up";
                case Hazard.Falling: return "falling";
                case Hazard.ContactLost: return "contact lost";
                default: return hazard.ToString();
            }
        }
    }
}
