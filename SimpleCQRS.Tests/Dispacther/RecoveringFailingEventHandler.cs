using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Dispacther
{
    internal sealed class RecoveringFailingEventHandler : INotificationHandler<FailingEvent>
    {
        private readonly TestLog _log;

        public RecoveringFailingEventHandler(TestLog log)
        {
            _log = log;
        }

        public Task Handle(FailingEvent notification, CancellationToken cancellationToken)
        {
            _log.Entries.Add("recovered");
            return Task.CompletedTask;
        }
    }
}
