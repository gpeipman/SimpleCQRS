using System.Threading;
using System.Threading.Tasks;
using SimpleCQRS.Tests.Dispacther;

namespace SimpleCQRS.Tests.ExactTypeResolution
{
    internal sealed class MyEventHandler : INotificationHandler<IMyEvent>
    {
        private readonly TestLog _log;

        public MyEventHandler(TestLog log)
        {
            _log = log;
        }

        public Task Handle(IMyEvent notification, CancellationToken cancellationToken)
        {
            _log.Entries.Add("interface-notification");
            return Task.CompletedTask;
        }
    }
}
