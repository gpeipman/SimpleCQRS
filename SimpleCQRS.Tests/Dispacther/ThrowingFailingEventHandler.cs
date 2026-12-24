using System;
using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Dispacther
{
    internal sealed class ThrowingFailingEventHandler : INotificationHandler<FailingEvent>
    {
        public Task Handle(FailingEvent notification, CancellationToken cancellationToken) => throw new InvalidOperationException("notification failed");
    }
}
