using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Cancellation
{
    internal sealed class CancellationRequestHandler : IRequestHandler<CancellationRequest, string>
    {
        private readonly IDispatcher _dispatcher;
        private readonly CancellationProbe _probe;

        public CancellationRequestHandler(IDispatcher dispatcher, CancellationProbe probe)
        {
            _dispatcher = dispatcher;
            _probe = probe;
        }

        public async Task<string> Handle(CancellationRequest request, CancellationToken cancellationToken)
        {
            _probe.RequestCalls++;
            _probe.RequestToken = cancellationToken;

            if (request.PublishCancelNotification)
            {
                await _dispatcher.Publish(new CancelNotification { Cts = request.Cts }, cancellationToken);
            }

            if (request.PublishNotifications)
            {
                await _dispatcher.Publish(new CancellationNotification(), cancellationToken);
            }

            if (request.CancelDuringHandler)
            {
                request.Cts.Cancel();
                cancellationToken.ThrowIfCancellationRequested();
            }

            return "ok";
        }
    }
}
