using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Cancellation
{
    internal sealed class CancellationNotificationHandler : INotificationHandler<CancellationNotification>
    {
        private readonly CancellationProbe _probe;

        public CancellationNotificationHandler(CancellationProbe probe)
        {
            _probe = probe;
        }

        public Task Handle(CancellationNotification notification, CancellationToken cancellationToken)
        {
            _probe.NotificationCalls++;
            _probe.NotificationToken = cancellationToken;
            return Task.CompletedTask;
        }
    }
}
