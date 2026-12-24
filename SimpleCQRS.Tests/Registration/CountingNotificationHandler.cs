using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS.Tests.Registration
{
    internal sealed class CountingNotificationHandler : INotificationHandler<CountingNotification>
    {
        private readonly Counter _counter;

        public CountingNotificationHandler(Counter counter)
        {
            _counter = counter;
        }

        public Task Handle(CountingNotification notification, CancellationToken cancellationToken)
        {
            _counter.Count++;
            return Task.CompletedTask;
        }
    }
}
