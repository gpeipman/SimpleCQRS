using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace SimpleCQRS
{
    public static class DispatcherExtensions
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AddDispatcher(this IServiceCollection services)
        {
            var assemblies = new[] { Assembly.GetEntryAssembly(), Assembly.GetCallingAssembly() }
                .Where(a => a != null)
                .Distinct()
                .ToArray();

            AddDispatcher(services, assemblies);
        }

        public static void AddDispatcher(this IServiceCollection services, Assembly[] assemblies)
        {
            if (services is null)
            {
                throw new ArgumentNullException(nameof(services));
            }

            if (assemblies is null)
            {
                throw new ArgumentNullException(nameof(assemblies));
            }

            if (assemblies.Any(a => a is null))
            {
                throw new ArgumentException("Assembly array must not contain null entries.", nameof(assemblies));
            }

            var types = GetCandidateTypes(assemblies);

            services.TryAddScoped<IDispatcher, Dispatcher>();
            services.TryAddScoped<IRequestDispatcher, RequestDispatcher>();

            AddRequestHandlers(services, types);
            AddNotificationHandlers(services, types);
        }

        private static void AddRequestHandlers(IServiceCollection services, Type[] types)
        {
            var handlerInterface = typeof(IRequestHandler<,>);

            foreach (var impl in types)
            {
                foreach (var iface in impl.GetInterfaces())
                {
                    if (!iface.IsGenericType || iface.GetGenericTypeDefinition() != handlerInterface)
                    {
                        continue;
                    }

                    var args = iface.GetGenericArguments();
                    if (typeof(IRequest<>).MakeGenericType(args[1]).IsAssignableFrom(args[0]))
                    {
                        services.TryAddEnumerable(ServiceDescriptor.Scoped(iface, impl));
                    }
                }
            }
        }

        private static void AddNotificationHandlers(IServiceCollection services, Type[] types)
        {
            var handlerInterface = typeof(INotificationHandler<>);

            foreach (var impl in types)
            {
                foreach (var iface in impl.GetInterfaces())
                {
                    if (iface.IsGenericType && iface.GetGenericTypeDefinition() == handlerInterface)
                    {
                        services.TryAddEnumerable(ServiceDescriptor.Scoped(iface, impl));
                    }
                }
            }
        }

        private static Type[] GetCandidateTypes(Assembly[] assemblies)
        {
            return assemblies
                .SelectMany(GetLoadableTypes)
                .Where(t => t.IsClass && !t.IsAbstract && !t.ContainsGenericParameters)
                .ToArray();
        }

        private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                return ex.Types.Where(t => t != null);
            }
        }
    }
}
