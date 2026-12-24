using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SimpleCQRS.Tests.Dispacther;
using Xunit;

namespace SimpleCQRS.Tests.ExactTypeResolution
{
    public class InterfaceNotificationResolutionTests
    {
        // Tahtlik disain: INotificationHandler<IMyEvent> ei käsitle IMyEvent implementatsioone.
        // INotificationHandler-i `in` üksinda ei aitaks, sest MS.DI ei tee variance-matchingut.

        [Fact]
        public async Task NotificationImplementingInterface_DoesNotFallBackToInterfaceHandler()
        {
            var log = new TestLog();
            using var provider = ExactTypeTestSetup.CreateProvider(log);
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => dispatcher.Dispatch(new MyEventRequest()));

            Assert.Contains(nameof(MyEvent), exception.Message);
            Assert.Empty(log.Entries);
        }
    }
}
