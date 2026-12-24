using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS
{
    public interface INotificationHandler<TNotification> where TNotification : INotification
    {
        Task Handle(TNotification notification, CancellationToken cancellationToken);
    }
}
