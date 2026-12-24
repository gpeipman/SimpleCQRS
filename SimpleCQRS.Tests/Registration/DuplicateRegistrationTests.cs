using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace SimpleCQRS.Tests.Registration
{
    public class DuplicateRegistrationTests
    {
        private static ServiceCollection CreateServices()
        {
            var services = new ServiceCollection();
            var assembly = typeof(DuplicateRegistrationTests).Assembly;
            services.AddDispatcher(new[] { assembly });
            services.AddDispatcher(new[] { assembly });
            return services;
        }

        [Fact]
        public void AddDispatcher_CalledTwice_NotificationHandlerRegisteredOnce()
        {
            var services = CreateServices();

            Assert.Single(services, d => d.ServiceType == typeof(INotificationHandler<CountingNotification>));

            services.AddSingleton<Counter>();
            using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            using var scope = provider.CreateScope();
            var handlers = scope.ServiceProvider.GetServices<INotificationHandler<CountingNotification>>();

            Assert.Single(handlers);
            Assert.IsType<CountingNotificationHandler>(handlers.Single());
        }

        [Fact]
        public async Task AddDispatcher_CalledTwice_NotificationHandledOnce()
        {
            var counter = new Counter();
            var services = CreateServices();
            services.AddSingleton(counter);

            using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            await dispatcher.Dispatch(new CountingRequest());

            Assert.Equal(1, counter.Count);
        }

        [Fact]
        public void AddDispatcher_DifferentHandlersForSameNotification_BothRegistered()
        {
            var services = CreateServices();

            Assert.Equal(2, services.Count(d => d.ServiceType == typeof(INotificationHandler<FanOutNotification>)));

            using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            using var scope = provider.CreateScope();
            var handlers = scope.ServiceProvider.GetServices<INotificationHandler<FanOutNotification>>().ToArray();

            Assert.Equal(2, handlers.Length);
            Assert.Contains(handlers, h => h is FirstFanOutHandler);
            Assert.Contains(handlers, h => h is SecondFanOutHandler);
        }
    }
}
