namespace Cozmos.Library.Speech
{
    /// <summary>One tone in a chirp. It slides from one pitch to another.</summary>
    public class Note
    {
        /// <param name="startHz">Pitch at the start. 0 makes a pause.</param>
        /// <param name="endHz">Pitch at the end.</param>
        /// <param name="milliseconds">How long it lasts.</param>
        public Note(float startHz, float endHz, int milliseconds)
        {
            StartHz = startHz;
            EndHz = endHz;
            Milliseconds = milliseconds;
        }

        public float StartHz { get; }
        public float EndHz { get; }
        public int Milliseconds { get; }
    }
}
