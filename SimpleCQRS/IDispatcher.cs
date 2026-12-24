using System.Threading.Tasks;

namespace SimpleCQRS
{
    public interface IDispatcher
    {
        Task<TResponse> Dispatch<TResponse>(IRequest<TResponse> request);
        Task Publish<TNotification>(TNotification notification) where TNotification : INotification;
    }
}
