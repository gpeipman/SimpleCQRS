using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace SimpleCQRS.Tests.Dispacther
{
    public class NotificationHandlerExceptionWithoutLoggerTests
    {
        // Tahtlik disain: vaikimisi strateegia on log-and-continue ja ILogger<Dispatcher> on valikuline,
        // seega ilma logger'ita ei kandu notifikatsioonihandler'i erand kutsujale.

        [Fact]
        public async Task NotificationHandlerException_WithoutLogger_IsIgnored()
        {
            var log = new TestLog();
            using var provider = DispatcherTests.CreateProvider(log, registerLogger: false);
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            await dispatcher.Dispatch(new FailingNotificationRequest());

            Assert.Equal(new[] { "request:failing-notification", "recovered" }, log.Entries);
        }
    }
}
