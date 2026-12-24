using Microsoft.Extensions.DependencyInjection;
using SimpleCQRS.Tests.Dispacther;

namespace SimpleCQRS.Tests.ExactTypeResolution
{
    internal static class ExactTypeTestSetup
    {
        public static ServiceProvider CreateProvider(TestLog log)
        {
            var services = new ServiceCollection();
            services.AddDispatcher(new[] { typeof(ExactTypeTestSetup).Assembly });
            services.AddSingleton(log);
            return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        }
    }
}
