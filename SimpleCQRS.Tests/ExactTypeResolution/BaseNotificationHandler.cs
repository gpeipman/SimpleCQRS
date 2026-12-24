using System.Threading;
using System.Threading.Tasks;
using SimpleCQRS.Tests.Dispacther;

namespace SimpleCQRS.Tests.ExactTypeResolution
{
    internal sealed class BaseNotificationHandler : INotificationHandler<BaseNotification>
    {
        private readonly TestLog _log;

        public BaseNotificationHandler(TestLog log)
        {
            _log = log;
        }

        public Task Handle(BaseNotification notification, CancellationToken cancellationToken)
        {
            _log.Entries.Add("base-notification");
            return Task.CompletedTask;
        }
    }
}
