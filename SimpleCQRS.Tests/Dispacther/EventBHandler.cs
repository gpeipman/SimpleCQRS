using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Dispacther
{
    internal sealed class EventBHandler : INotificationHandler<EventB>
    {
        private readonly TestLog _log;

        public EventBHandler(TestLog log)
        {
            _log = log;
        }

        public Task Handle(EventB notification, CancellationToken cancellationToken)
        {
            _log.Entries.Add("B:" + notification.Payload);
            return Task.CompletedTask;
        }
    }
}
