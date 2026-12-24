using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace SimpleCQRS.Tests.Cancellation
{
    public class CancellationTokenPropagationTests
    {
        [Fact]
        public async Task CancellationToken_ReachesPipelineRequestAndNotificationHandlers()
        {
            var probe = new CancellationProbe();
            var services = CancellationTestSetup.CreateServices(probe);
            services.AddScoped<IPipelineHandler<IRequest<string>, string>, CapturingPipelineHandler>();

            using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();
            using var cts = new CancellationTokenSource();

            var result = await dispatcher.Dispatch(
                new CancellationRequest { PublishNotifications = true }, cts.Token);

            Assert.Equal("ok", result);
            Assert.Equal(1, probe.PipelineCalls);
            Assert.Equal(cts.Token, probe.PipelineToken);
            Assert.Equal(1, probe.RequestCalls);
            Assert.Equal(cts.Token, probe.RequestToken);
            Assert.Equal(1, probe.NotificationCalls);
            Assert.Equal(cts.Token, probe.NotificationToken);
        }

        [Fact]
        public async Task AlreadyCancelledToken_ThrowsBeforeHandlersRun()
        {
            var probe = new CancellationProbe();
            using var provider = CancellationTestSetup.CreateServices(probe)
                .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => dispatcher.Dispatch(new CancellationRequest(), cts.Token));

            Assert.Equal(0, probe.RequestCalls);
            Assert.Equal(0, probe.NotificationCalls);
        }
    }
}
