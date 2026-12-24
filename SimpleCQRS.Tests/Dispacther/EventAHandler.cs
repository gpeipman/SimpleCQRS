using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Dispacther
{
    internal sealed class EventAHandler : INotificationHandler<EventA>
    {
        private readonly IDispatcher _dispatcher;
        private readonly TestLog _log;

        public EventAHandler(IDispatcher dispatcher, TestLog log)
        {
            _dispatcher = dispatcher;
            _log = log;
        }

        public async Task Handle(EventA notification, CancellationToken cancellationToken)
        {
            _log.Entries.Add("A:" + notification.Payload);

            if (notification.Payload == "cascade")
            {
                await _dispatcher.Publish(new EventB { Payload = "cascaded" });
            }
        }
    }
}
