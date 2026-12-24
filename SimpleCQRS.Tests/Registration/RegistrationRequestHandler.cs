using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Registration
{
    internal sealed class RegistrationRequestHandler : IRequestHandler<RegistrationRequest, string>
    {
        public Task<string> Handle(RegistrationRequest request, CancellationToken cancellationToken) => Task.FromResult("ok");
    }
}
