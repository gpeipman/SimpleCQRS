using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS
{
    internal interface IPipelineDispatcher<TRequest, TResponse>
    {
        Task<TResponse> Execute(TRequest request, CancellationToken cancellationToken);
    }
}
