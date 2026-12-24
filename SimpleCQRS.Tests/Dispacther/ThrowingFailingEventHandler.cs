using System;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Dispacther
{
    internal sealed class ThrowingFailingEventHandler : INotificationHandler<FailingEvent>
    {
        public Task Handle(FailingEvent notification) => throw new InvalidOperationException("notification failed");
    }
}
