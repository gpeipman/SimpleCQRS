using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Registration
{
    // TRequest on IRequest<int> interface; GetInterfaces() ei sisalda tüüpi ennast,
    // mistõttu vana FirstOrDefault-põhine kontroll viskas NullReferenceException'i.
    internal sealed class InterfaceRequestHandler : IRequestHandler<IRequest<int>, int>
    {
        public Task<int> Handle(IRequest<int> request) => Task.FromResult(0);
    }
}
