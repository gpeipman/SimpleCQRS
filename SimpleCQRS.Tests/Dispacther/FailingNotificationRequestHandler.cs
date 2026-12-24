using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Dispacther
{
    internal sealed class FailingNotificationRequestHandler : IRequestHandler<FailingNotificationRequest, string>
    {
        private readonly IDispatcher _dispatcher;
        private readonly TestLog _log;

        public FailingNotificationRequestHandler(IDispatcher dispatcher, TestLog log)
        {
            _dispatcher = dispatcher;
            _log = log;
        }

        public async Task<string> Handle(FailingNotificationRequest request, CancellationToken cancellationToken)
        {
            _log.Entries.Add("request:failing-notification");
            await _dispatcher.Publish(new FailingEvent());
            return "ok";
        }
    }
}
