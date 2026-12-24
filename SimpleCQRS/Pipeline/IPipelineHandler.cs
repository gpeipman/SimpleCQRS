using System;
using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS
{
    public interface IPipelineHandler<TRequest, TResponse>
    {
        Task<TResponse> Handle(TRequest request, Func<Task<TResponse>> next, CancellationToken cancellationToken);
    }
}
