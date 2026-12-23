using System.Text.Json.Serialization;

namespace Cozmos.Api.Jobs
{
    /// <summary>Something Cozmo was asked to do.</summary>
    public class Job
    {
        public Job(int id, string name, bool moves)
        {
            Id = id;
            Name = name;
            Moves = moves;
        }

        public int Id { get; }

        public string Name { get; }

        /// <summary>True until he is done.</summary>
        public bool IsRunning { get; private set; } = true;

        /// <summary>True if he did all of it. False while it runs, or if something ended it early.</summary>
        public bool IsComplete { get; private set; }

        /// <summary>What really happened.</summary>
        public string Message { get; private set; } = "Still running";

        /// <summary>Whether Stop has to end it.</summary>
        [JsonIgnore]
        public bool Moves { get; }

        /// <summary>The work itself. It fails if Cozmo refused.</summary>
        [JsonIgnore]
        public Task Work { get; set; } = Task.CompletedTask;

        public void Finish(bool isComplete, string message)
        {
            Message = message;
            IsComplete = isComplete;
            IsRunning = false;
        }
    }
}
