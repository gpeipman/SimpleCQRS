using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Registration
{
    internal sealed class FirstFanOutHandler : INotificationHandler<FanOutNotification>
    {
        public Task Handle(FanOutNotification notification, CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
