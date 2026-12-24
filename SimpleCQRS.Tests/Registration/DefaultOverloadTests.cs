using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace SimpleCQRS.Tests.Registration
{
    public class DefaultOverloadTests
    {
        [Fact]
        public void AddDispatcher_WithoutArguments_ScansCallingAssembly()
        {
            var services = new ServiceCollection();
            services.AddDispatcher();

            using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            using var scope = provider.CreateScope();

            Assert.NotNull(scope.ServiceProvider.GetService<IDispatcher>());
            Assert.NotNull(scope.ServiceProvider.GetService<IRequestHandler<RegistrationRequest, string>>());
            Assert.NotNull(scope.ServiceProvider.GetService<INotificationHandler<RegistrationNotification>>());
        }
    }
}
