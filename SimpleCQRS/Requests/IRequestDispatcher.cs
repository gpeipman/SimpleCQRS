using System.Threading.Tasks;

namespace SimpleCQRS
{
    internal interface IRequestDispatcher
    {
        //Task<TResponse> Dispatch<TResponse>(IRequest<TResponse> request);
        object GetHandler<TResponse>(IRequest<TResponse> request);
    }
}
