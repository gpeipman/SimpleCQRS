using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Dispacther
{
    internal sealed class UnhandledNotificationRequestHandler : IRequestHandler<UnhandledNotificationRequest, string>
    {
        private readonly IDispatcher _dispatcher;

        public UnhandledNotificationRequestHandler(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        public async Task<string> Handle(UnhandledNotificationRequest request, CancellationToken cancellationToken)
        {
            await _dispatcher.Publish(new UnhandledEvent());
            return "ok";
        }
    }
}
