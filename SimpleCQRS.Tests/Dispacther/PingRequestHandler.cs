using System;
using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Dispacther
{
    internal sealed class PingRequestHandler : IRequestHandler<PingRequest, string>
    {
        private readonly IDispatcher _dispatcher;
        private readonly TestLog _log;

        public PingRequestHandler(IDispatcher dispatcher, TestLog log)
        {
            _dispatcher = dispatcher;
            _log = log;
        }

        public async Task<string> Handle(PingRequest request, CancellationToken cancellationToken)
        {
            _log.Entries.Add("request:" + request.Value);

            if (request.PublishEvents)
            {
                await _dispatcher.Publish(new EventA { Payload = request.Payload });
                await _dispatcher.Publish(new EventB { Payload = request.Payload });
            }

            if (request.Fail)
            {
                throw new InvalidOperationException("request failed");
            }

            return request.Value;
        }
    }
}
