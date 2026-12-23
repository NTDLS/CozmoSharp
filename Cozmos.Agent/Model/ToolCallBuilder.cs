namespace Cozmos.Agent.Model
{
    /// <summary>Puts the pieces of the tool calls in one reply back together.</summary>
    public class ToolCallBuilder
    {
        private readonly SortedDictionary<int, ToolCall> _calls = new SortedDictionary<int, ToolCall>();

        public void Add(ToolCallPiece piece)
        {
            if (!_calls.TryGetValue(piece.Index, out ToolCall? call))
            {
                call = new ToolCall();
                _calls.Add(piece.Index, call);
            }
            call.Id = piece.Id == "" ? call.Id : piece.Id;
            call.Name = piece.Name == "" ? call.Name : piece.Name;
            call.Arguments += piece.Arguments;
        }

        /// <summary>Call this when the reply is complete.</summary>
        public List<ToolCall> Build()
        {
            foreach (ToolCall call in _calls.Values)
            {
                call.Id = call.Id == "" ? $"call_{Guid.NewGuid():N}" : call.Id;
                call.Arguments = string.IsNullOrWhiteSpace(call.Arguments) ? "{}" : call.Arguments;
            }
            return _calls.Values.ToList();
        }
    }
}
