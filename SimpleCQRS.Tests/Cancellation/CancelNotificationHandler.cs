using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Cancellation
{
    internal sealed class CancelNotificationHandler : INotificationHandler<CancelNotification>
    {
        private readonly CancellationProbe _probe;

        public CancelNotificationHandler(CancellationProbe probe)
        {
            _probe = probe;
        }

        public Task Handle(CancelNotification notification, CancellationToken cancellationToken)
        {
            _probe.CancelNotificationCalls++;
            notification.Cts.Cancel();
            cancellationToken.ThrowIfCancellationRequested();
            return Task.CompletedTask;
        }
    }
}
