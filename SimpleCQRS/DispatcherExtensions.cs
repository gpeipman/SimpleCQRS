using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace SimpleCQRS
{
    public static class DispatcherExtensions
    {
        public static void AddDispatcher(this IServiceCollection services)
        {
            var assemblies = new[] { Assembly.GetExecutingAssembly() };

            AddRequestsFromAssembly(services, assemblies);
            AddNotificationsFromAssembly(services, assemblies);
        }

        public static void AddDispatcher(this IServiceCollection services, Assembly[] assemblies)
        {
            AddRequestsFromAssembly(services, assemblies);
            AddNotificationsFromAssembly(services, assemblies);
        }

        private static void AddRequestsFromAssembly(this IServiceCollection services, Assembly[] assemblies)
        {
            services.TryAddScoped<IDispatcher, Dispatcher>();
            services.TryAddScoped<IRequestDispatcher, RequestDispatcher>();

            var handlerInterface = typeof(IRequestHandler<,>);
            var requestInterface = typeof(IRequest<>);
            var types = assemblies.SelectMany(a => a.GetTypes()).ToArray();

            foreach (var impl in types.Where(t => t != null && !t.IsAbstract && !t.IsInterface))
            {
                Debug.WriteLine($"Scanning type: {impl.FullName}");

                var matchingInterfaces = impl.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterface);
                Debug.WriteLine($"  Found {matchingInterfaces.Count()} matching interfaces.");

                foreach (var iface in matchingInterfaces)
                {
                    var requestArg = iface.GetGenericArguments()[0];
                    var baseType = requestArg.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == requestInterface);

                    var requestArgDef = baseType.GetGenericTypeDefinition();
                    if (baseType.IsGenericType && requestArgDef == requestInterface)
                    {
                        Debug.WriteLine("  Adding to service collection");
                        Debug.WriteLine("  Interface: " + iface);
                        Debug.WriteLine("  Implementation: " + impl);
                        services.AddScoped(iface, impl);
                    }
                }
            }
        }

        private static void AddNotificationsFromAssembly(this IServiceCollection services, Assembly[] assemblies)
        {
            var handlerInterface = typeof(INotificationHandler<>);
            var requestInterface = typeof(INotification);
            var types = assemblies.SelectMany(a => a.GetTypes()).ToArray();

            foreach (var impl in types.Where(t => t != null && !t.IsAbstract && !t.IsInterface))
            {
                Debug.WriteLine($"Scanning type: {impl.FullName}");

                var matchingInterfaces = impl.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterface);
                Debug.WriteLine($"  Found {matchingInterfaces.Count()} matching interfaces.");

                foreach (var iface in matchingInterfaces)
                {
                    Debug.WriteLine("  Adding to service collection");
                    Debug.WriteLine("  Interface: " + iface);
                    Debug.WriteLine("  Implementation: " + impl);

                    services.AddScoped(iface, impl);
                }

                services.AddScoped(impl);
            }
        }
    }
}