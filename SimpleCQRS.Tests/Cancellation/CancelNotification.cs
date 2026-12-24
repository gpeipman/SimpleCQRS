using System.Threading;

namespace SimpleCQRS.Tests.Cancellation
{
    internal sealed class CancelNotification : INotification
    {
        public CancellationTokenSource Cts;
    }
}
