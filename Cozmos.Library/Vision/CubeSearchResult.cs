namespace Cozmos.Library.Vision
{
    /// <summary>What happened when Cozmo looked for a cube.</summary>
    public class CubeSearchResult
    {
        public CubeSearchResult(SeenCube? cube, string message)
        {
            Cube = cube;
            Message = message;
        }

        /// <summary>Where the cube is now that he faces it, or null if he does not see it.</summary>
        public SeenCube? Cube { get; }

        public string Message { get; }
    }
}
