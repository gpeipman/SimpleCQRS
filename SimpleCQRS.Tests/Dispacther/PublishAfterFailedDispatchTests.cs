using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace SimpleCQRS.Tests.Dispacther
{
    public class PublishAfterFailedDispatchTests
    {
        [Fact]
        public async Task Publish_AfterFailedDispatch_ThrowsAgain()
        {
            using var provider = DispatcherTests.CreateProvider(new TestLog());
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => dispatcher.Dispatch(new PingRequest { Value = "fail", Fail = true }));

            await Assert.ThrowsAsync<InvalidOperationException>(() => dispatcher.Publish(new EventA()));
        }
    }
}
