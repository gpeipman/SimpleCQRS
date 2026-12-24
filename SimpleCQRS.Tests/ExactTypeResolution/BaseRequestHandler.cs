using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.ExactTypeResolution
{
    internal sealed class BaseRequestHandler : IRequestHandler<BaseRequest, string>
    {
        public Task<string> Handle(BaseRequest request, CancellationToken cancellationToken)
            => Task.FromResult("base");
    }
}
