using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Registration
{
    internal sealed class RegistrationRequestHandler : IRequestHandler<RegistrationRequest, string>
    {
        public Task<string> Handle(RegistrationRequest request) => Task.FromResult("ok");
    }
}
