using Cozmos.Api.Jobs;

namespace Cozmos.Api.Replies
{
    /// <summary>What happened, and how Cozmo is afterward.</summary>
    public class ActionReply
    {
        public ActionReply(Job job, StatusReply status)
        {
            Job = job;
            Status = status;
        }

        public Job Job { get; }

        public StatusReply Status { get; }
    }
}
