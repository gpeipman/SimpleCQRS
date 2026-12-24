using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SimpleCQRS.Tests.Dispacther;
using Xunit;

namespace SimpleCQRS.Tests.ExactTypeResolution
{
    public class ExactTypeResolutionTests
    {
        // Tahtlik disain: handler'eid otsitakse ainult sõnumi täpse tüübi järgi,
        // mitte pärimishierarhia baastüüpide järgi.

        [Fact]
        public async Task DerivedRequest_DoesNotFallBackToBaseHandler()
        {
            using var provider = ExactTypeTestSetup.CreateProvider(new TestLog());
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => dispatcher.Dispatch<string>(new DerivedRequest()));

            Assert.Contains("No request handler registered", exception.Message);
            Assert.Contains(nameof(DerivedRequest), exception.Message);
        }

        [Fact]
        public async Task DerivedNotification_DoesNotFallBackToBaseHandler()
        {
            var log = new TestLog();
            using var provider = ExactTypeTestSetup.CreateProvider(log);
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => dispatcher.Dispatch(new DerivedNotificationRequest()));

            Assert.Contains(nameof(DerivedNotification), exception.Message);
            Assert.Empty(log.Entries);
        }
    }
}
