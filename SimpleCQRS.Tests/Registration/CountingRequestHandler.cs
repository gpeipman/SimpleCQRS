using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Registration
{
    internal sealed class CountingRequestHandler : IRequestHandler<CountingRequest, string>
    {
        private readonly IDispatcher _dispatcher;

        public CountingRequestHandler(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        public async Task<string> Handle(CountingRequest request, CancellationToken cancellationToken)
        {
            await _dispatcher.Publish(new CountingNotification());
            return "ok";
        }
    }
}
