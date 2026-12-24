using System.Collections.Concurrent;

namespace Cozmos.Agent
{
    /// <summary>What the user wrote while Cozmo was busy. He reads it after the step he is working on.</summary>
    public class Inbox
    {
        private readonly ConcurrentQueue<string> _texts = new ConcurrentQueue<string>();

        public bool HasMessages => !_texts.IsEmpty;

        public void Add(string text)
        {
            _texts.Enqueue(text);
        }

        /// <summary>Returns everything, oldest first, and empties the inbox.</summary>
        public List<string> TakeAll()
        {
            List<string> texts = new List<string>();
            while (_texts.TryDequeue(out string? text))
            {
                texts.Add(text);
            }
            return texts;
        }
    }
}
