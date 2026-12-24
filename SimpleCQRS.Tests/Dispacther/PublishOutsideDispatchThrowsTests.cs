using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace SimpleCQRS.Tests.Dispacther
{
    public class PublishOutsideDispatchThrowsTests
    {
        [Fact]
        public async Task PublishOutsideDispatch_ThrowsInvalidOperationException()
        {
            using var provider = DispatcherTests.CreateProvider(new TestLog());
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            await Assert.ThrowsAsync<InvalidOperationException>(() => dispatcher.Publish(new EventA()));
        }
    }
}
