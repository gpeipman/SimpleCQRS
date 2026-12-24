using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Registration
{
    internal sealed class RegistrationNotificationHandler : INotificationHandler<RegistrationNotification>
    {
        public Task Handle(RegistrationNotification notification, CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
