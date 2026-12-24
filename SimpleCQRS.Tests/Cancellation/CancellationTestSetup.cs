using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SimpleCQRS.Tests.Dispacther;

namespace SimpleCQRS.Tests.Cancellation
{
    internal static class CancellationTestSetup
    {
        public static ServiceCollection CreateServices(CancellationProbe probe, CapturingLogger logger = null)
        {
            var services = new ServiceCollection();
            services.AddDispatcher(new[] { typeof(CancellationProbe).Assembly });
            services.AddSingleton(probe);
            if (logger != null)
            {
                services.AddSingleton<ILogger<Dispatcher>>(logger);
            }

            return services;
        }
    }
}
