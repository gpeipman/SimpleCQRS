using System.Threading;

namespace SimpleCQRS.Tests.Cancellation
{
    internal sealed class CancellationRequest : IRequest<string>
    {
        public CancellationTokenSource Cts;
        public bool PublishNotifications;
        public bool PublishCancelNotification;
        public bool CancelDuringHandler;
    }
}
