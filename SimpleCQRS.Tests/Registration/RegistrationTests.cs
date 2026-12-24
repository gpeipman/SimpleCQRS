using System;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace SimpleCQRS.Tests.Registration
{
    public class RegistrationTests
    {
        [Fact]
        public void AddDispatcher_RegistersOnlyHandlers()
        {
            var services = new ServiceCollection();
            services.AddDispatcher(new[] { typeof(RegistrationTests).Assembly });

            using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            using var scope = provider.CreateScope();

            Assert.Null(scope.ServiceProvider.GetService<UnrelatedType>());
            Assert.NotNull(scope.ServiceProvider.GetService<IRequestHandler<RegistrationRequest, string>>());
            Assert.NotNull(scope.ServiceProvider.GetService<INotificationHandler<RegistrationNotification>>());
        }

        [Fact]
        public void AddDispatcher_InterfaceRequestAndOpenGeneric_DoNotBreakRegistration()
        {
            var services = new ServiceCollection();
            services.AddDispatcher(new[] { typeof(RegistrationTests).Assembly });

            using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            using var scope = provider.CreateScope();

            Assert.NotNull(scope.ServiceProvider.GetService<IRequestHandler<IRequest<int>, int>>());
            Assert.NotNull(scope.ServiceProvider.GetService<IRequestHandler<RegistrationRequest, string>>());
        }

        [Fact]
        public void AddDispatcher_NullArguments_ThrowBeforeMutatingServices()
        {
            var services = new ServiceCollection();

            var servicesException = Assert.Throws<ArgumentNullException>(
                () => DispatcherExtensions.AddDispatcher(null, new[] { typeof(RegistrationTests).Assembly }));
            Assert.Equal("services", servicesException.ParamName);

            var assembliesException = Assert.Throws<ArgumentNullException>(
                () => services.AddDispatcher(null));
            Assert.Equal("assemblies", assembliesException.ParamName);
            Assert.Empty(services);

            var entryException = Assert.Throws<ArgumentException>(
                () => services.AddDispatcher(new Assembly[] { null }));
            Assert.Equal("assemblies", entryException.ParamName);
            Assert.Empty(services);
        }
    }
}
