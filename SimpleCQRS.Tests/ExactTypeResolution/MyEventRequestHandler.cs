using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.ExactTypeResolution
{
    internal sealed class MyEventRequestHandler : IRequestHandler<MyEventRequest, string>
    {
        private readonly IDispatcher _dispatcher;

        public MyEventRequestHandler(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        public async Task<string> Handle(MyEventRequest request, CancellationToken cancellationToken)
        {
            await _dispatcher.Publish(new MyEvent(), cancellationToken);
            return "ok";
        }
    }
}
