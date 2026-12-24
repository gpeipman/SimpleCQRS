using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS
{
    internal class PipelineDispatcher<TRequest, TResponse> : IPipelineDispatcher<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IPipelineHandler<TRequest, TResponse>> _behaviors;
        private readonly Func<TRequest, CancellationToken, Task<TResponse>> _handler;

        public PipelineDispatcher(
            IEnumerable<IPipelineHandler<TRequest, TResponse>> behaviors,
            Func<TRequest, CancellationToken, Task<TResponse>> handler)
        {
            _behaviors = behaviors;
            _handler = handler;
        }

        public Task<TResponse> Execute(TRequest request, CancellationToken cancellationToken)
        {
            // viimane samm on handler
            Func<Task<TResponse>> next = () => _handler(request, cancellationToken);

            // wrapime kõik behavior’id ümber handleri
            foreach (var behavior in _behaviors.Reverse())
            {
                var current = next;
                next = () => behavior.Handle(request, current, cancellationToken);
            }

            return next();
        }
    }
}
