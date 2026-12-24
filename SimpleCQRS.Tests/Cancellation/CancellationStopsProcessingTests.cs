using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SimpleCQRS.Tests.Dispacther;
using Xunit;

namespace SimpleCQRS.Tests.Cancellation
{
    public class CancellationStopsProcessingTests
    {
        [Fact]
        public async Task CancellationDuringNotifications_StopsImmediatelyAndIsNotLoggedAsError()
        {
            var probe = new CancellationProbe();
            var logger = new CapturingLogger();
            using var provider = CancellationTestSetup.CreateServices(probe, logger)
                .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();
            using var cts = new CancellationTokenSource();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => dispatcher.Dispatch(
                new CancellationRequest
                {
                    Cts = cts,
                    PublishCancelNotification = true,
                    PublishNotifications = true
                },
                cts.Token));

            Assert.Equal(1, probe.CancelNotificationCalls);
            Assert.Equal(0, probe.NotificationCalls);
            Assert.Empty(logger.Errors);

            // Eelmise katkestatud Dispatch-i notifikatsioonid ei leki järgmisse kutsesse.
            await dispatcher.Dispatch(new CancellationRequest { PublishNotifications = true });
            Assert.Equal(1, probe.NotificationCalls);
        }

        [Fact]
        public async Task CancellationDuringRequestHandler_DiscardsQueuedNotifications()
        {
            var probe = new CancellationProbe();
            using var provider = CancellationTestSetup.CreateServices(probe)
                .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();
            using var cts = new CancellationTokenSource();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => dispatcher.Dispatch(
                new CancellationRequest
                {
                    Cts = cts,
                    PublishNotifications = true,
                    CancelDuringHandler = true
                },
                cts.Token));

            Assert.Equal(1, probe.RequestCalls);
            Assert.Equal(0, probe.NotificationCalls);

            await dispatcher.Dispatch(new CancellationRequest { PublishNotifications = true });
            Assert.Equal(1, probe.NotificationCalls);
        }
    }
}
