using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.ExactTypeResolution
{
    internal sealed class DerivedNotificationRequestHandler : IRequestHandler<DerivedNotificationRequest, string>
    {
        private readonly IDispatcher _dispatcher;

        public DerivedNotificationRequestHandler(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        public async Task<string> Handle(DerivedNotificationRequest request, CancellationToken cancellationToken)
        {
            await _dispatcher.Publish(new DerivedNotification(), cancellationToken);
            return "ok";
        }
    }
}
