using System;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace SimpleCQRS.Tests.Dispacther
{
    public class PublishOutsideDispatchDoesNotRetainTests
    {
        [Fact]
        public void PublishOutsideDispatch_DoesNotRetainNotification()
        {
            using var provider = DispatcherTests.CreateProvider(new TestLog());
            using var scope = provider.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

            var reference = PublishAndForget(dispatcher);

            for (var i = 0; i < 20 && reference.IsAlive; i++)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

            Assert.False(reference.IsAlive);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static WeakReference PublishAndForget(IDispatcher dispatcher)
        {
            var notification = new EventA();
            Assert.ThrowsAsync<InvalidOperationException>(() => dispatcher.Publish(notification))
                .GetAwaiter().GetResult();
            return new WeakReference(notification);
        }
    }
}
