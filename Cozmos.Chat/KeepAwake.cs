using System.Runtime.InteropServices;

namespace Cozmos.Chat
{
    /// <summary>
    /// Keeps the PC from going to sleep until it is disposed, because Cozmo would lose his mind.
    /// The screen can still turn off. Create and dispose it on the same thread.
    /// </summary>
    public sealed class KeepAwake : IDisposable
    {
        private const uint SystemRequired = 0x00000001;
        private const uint Continuous = 0x80000000;

        public KeepAwake()
        {
            SetThreadExecutionState(Continuous | SystemRequired);
        }

        public void Dispose()
        {
            SetThreadExecutionState(Continuous);
        }

        [DllImport("kernel32.dll")]
        private static extern uint SetThreadExecutionState(uint flags);
    }
}
