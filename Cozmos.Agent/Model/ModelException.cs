namespace Cozmos.Agent.Model
{
    /// <summary>A problem with the model server, with a message that is fit to show to the user.</summary>
    public class ModelException : Exception
    {
        public ModelException(string message)
            : base(message)
        {
        }
    }
}
