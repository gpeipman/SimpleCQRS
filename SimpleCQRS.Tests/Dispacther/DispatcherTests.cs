using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace SimpleCQRS.Tests.Dispacther
{
    public class DispatcherTests
    {
        private static ServiceProvider CreateProvider(TestLog log, CapturingLogger logger = null, bool registerLogger = true)
        {
            var services = new ServiceCollection();
            // Registreeritakse enne AddDispatcher-it, et AddScoped(impl) ei varjaks meie TestLog-i.
            services.AddDispatcher(new[] { typeof(DispatcherTests).Assembly });
            services.AddSingleton(log);
            if (registerLogger)
            {
                services.AddSingleton<ILogger<Dispatcher>>(logger ?? new CapturingLogger());
            }

            return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        }

        [Fact]
        public async Task Dispatch_ProcessesNotificationsAfterHandlerCompletes_InFifoOrder()
        {
            var log = new TestLog();
            using var provider = CreateProvider(log);
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            var result = await dispatcher.Dispatch(new PingRequest
            {
                Value = "ok",
                PublishEvents = true,
                Payload = "1"
            });

            Assert.Equal("ok", result);
            Assert.Equal(new[] { "request:ok", "A:1", "B:1" }, log.Entries);
        }

        [Fact]
        public async Task Dispatch_ProcessesCascadingNotifications()
        {
            var log = new TestLog();
            using var provider = CreateProvider(log);
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            await dispatcher.Dispatch(new PingRequest
            {
                Value = "ok",
                PublishEvents = true,
                Payload = "cascade"
            });

            Assert.Equal(new[] { "request:ok", "A:cascade", "B:cascade", "B:cascaded" }, log.Entries);
        }

        [Fact]
        public async Task Dispatch_WhenRequestHandlerThrows_DiscardsQueuedNotifications()
        {
            var log = new TestLog();
            using var provider = CreateProvider(log);
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            await Assert.ThrowsAsync<InvalidOperationException>(() => dispatcher.Dispatch(new PingRequest
            {
                Value = "fail",
                Fail = true,
                PublishEvents = true,
                Payload = "discarded"
            }));

            Assert.Equal(new[] { "request:fail" }, log.Entries);

            // Järgmine Dispatch samal instantsil ei tohi töödelda eelmise kutse sündmusi.
            await dispatcher.Dispatch(new PingRequest { Value = "next" });
            Assert.Equal(new[] { "request:fail", "request:next" }, log.Entries);
        }

        [Fact]
        public async Task SequentialDispatches_OnSameDispatcher_ProcessOnlyOwnNotifications()
        {
            var log = new TestLog();
            using var provider = CreateProvider(log);
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            await dispatcher.Dispatch(new PingRequest { Value = "1", PublishEvents = true, Payload = "1" });

            await Assert.ThrowsAsync<InvalidOperationException>(() => dispatcher.Dispatch(new PingRequest
            {
                Value = "2",
                Fail = true,
                PublishEvents = true,
                Payload = "bad"
            }));

            await dispatcher.Dispatch(new PingRequest { Value = "3", PublishEvents = true, Payload = "3" });

            Assert.Equal(new[] { "request:1", "A:1", "B:1", "request:2", "request:3", "A:3", "B:3" }, log.Entries);
        }

        [Fact]
        public async Task Dispatch_WhenNotificationHandlerMissing_ThrowsInvalidOperationException()
        {
            using var provider = CreateProvider(new TestLog());
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => dispatcher.Dispatch(new UnhandledNotificationRequest()));

            Assert.Contains(nameof(UnhandledEvent), exception.Message);
        }

        [Fact]
        public async Task Dispatch_WhenRequestHandlerMissing_ThrowsExplicitInvalidOperationException()
        {
            using var provider = CreateProvider(new TestLog());
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => dispatcher.Dispatch(new UnhandledRequest()));

            Assert.Contains("No request handler registered", exception.Message);
        }

        [Fact]
        public async Task NotificationHandlerException_IsLoggedAndOtherHandlersContinue()
        {
            var log = new TestLog();
            var logger = new CapturingLogger();
            using var provider = CreateProvider(log, logger);
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            await dispatcher.Dispatch(new FailingNotificationRequest());

            Assert.Equal(new[] { "request:failing-notification", "recovered" }, log.Entries);
            Assert.Single(logger.Errors);
            Assert.IsType<InvalidOperationException>(logger.Errors[0]);
        }

        [Fact]
        public async Task Dispatch_WorksWithoutLoggerRegistered()
        {
            var log = new TestLog();
            using var provider = CreateProvider(log, registerLogger: false);
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            await dispatcher.Dispatch(new PingRequest { Value = "ok", PublishEvents = true, Payload = "1" });

            Assert.Equal(new[] { "request:ok", "A:1", "B:1" }, log.Entries);
        }

        [Fact]
        public async Task NullArguments_ThrowArgumentNullException()
        {
            using var provider = CreateProvider(new TestLog());
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            await Assert.ThrowsAsync<ArgumentNullException>(() => dispatcher.Dispatch<string>(null));
            await Assert.ThrowsAsync<ArgumentNullException>(() => dispatcher.Publish<EventA>(null));
        }
    }
}
