using System;
using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Cancellation
{
    internal sealed class CapturingPipelineHandler : IPipelineHandler<IRequest<string>, string>
    {
        private readonly CancellationProbe _probe;

        public CapturingPipelineHandler(CancellationProbe probe)
        {
            _probe = probe;
        }

        public Task<string> Handle(
            IRequest<string> request, Func<Task<string>> next, CancellationToken cancellationToken)
        {
            _probe.PipelineCalls++;
            _probe.PipelineToken = cancellationToken;
            return next();
        }
    }
}
