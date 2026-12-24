using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using Xunit;

namespace SimpleCQRS.Tests.Invokers
{
    public class InvokerCacheTests
    {
        [Fact]
        public void NotificationInvokerCache_DoesNotPinCollectibleType()
        {
            var reference = CreateAndCacheNotificationInvoker();
            AssertCollected(reference);
        }

        [Fact]
        public void RequestInvokerCache_DoesNotPinCollectibleType()
        {
            var reference = CreateAndCacheRequestInvoker();
            AssertCollected(reference);
        }

        private static void AssertCollected(WeakReference reference)
        {
            for (var i = 0; i < 20 && reference.IsAlive; i++)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

            Assert.False(reference.IsAlive);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static WeakReference CreateAndCacheNotificationInvoker()
        {
            var type = DefineDynamicType("DynamicNotification", typeof(INotification));
            var invokers = typeof(Dispatcher).Assembly.GetType("SimpleCQRS.HandlerInvokers");
            var method = invokers.GetMethod("GetNotificationInvoker", BindingFlags.Public | BindingFlags.Static);
            Assert.NotNull(method.Invoke(null, new object[] { type }));
            return new WeakReference(type);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static WeakReference CreateAndCacheRequestInvoker()
        {
            var type = DefineDynamicType("DynamicRequest", typeof(IRequest<string>));
            var invokers = typeof(Dispatcher).Assembly.GetType("SimpleCQRS.HandlerInvokers");
            var method = invokers.GetMethod("GetRequestInvoker", BindingFlags.Public | BindingFlags.Static)
                .MakeGenericMethod(typeof(string));
            Assert.NotNull(method.Invoke(null, new object[] { type }));
            return new WeakReference(type);
        }

        private static Type DefineDynamicType(string name, Type interfaceType)
        {
            var assembly = AssemblyBuilder.DefineDynamicAssembly(
                new AssemblyName("SimpleCQRS.Tests.Dynamic"), AssemblyBuilderAccess.RunAndCollect);
            var module = assembly.DefineDynamicModule("Main");
            var builder = module.DefineType(name, TypeAttributes.Public, typeof(object), new[] { interfaceType });
            return builder.CreateTypeInfo().AsType();
        }
    }
}
