using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace SimpleCQRS
{
    internal static class HandlerInvokers
    {
        private static class RequestInvoker<TRequest, TResponse> where TRequest : IRequest<TResponse>
        {
            public static Task<TResponse> Invoke(
                object handler, IRequest<TResponse> request, CancellationToken cancellationToken)
            {
                return ((IRequestHandler<TRequest, TResponse>)handler).Handle((TRequest)request, cancellationToken);
            }
        }

        private static class NotificationInvoker<TNotification> where TNotification : INotification
        {
            public static Task Invoke(
                object handler, INotification notification, CancellationToken cancellationToken)
            {
                return ((INotificationHandler<TNotification>)handler).Handle((TNotification)notification, cancellationToken);
            }
        }

        // Nõrgad võtmed: collectible AssemblyLoadContext ei jää cachinguga kinni.
        // Välisvõti on TResponse ja sisevõti requestType: nii ei teki tugevat tsüklit
        // läbi alati elava BCL-tüübi (nt string), mis osutaks tagasi requestType'ile.
        private static readonly ConditionalWeakTable<Type, ConditionalWeakTable<Type, Delegate>> RequestCache
            = new ConditionalWeakTable<Type, ConditionalWeakTable<Type, Delegate>>();

        private static readonly ConditionalWeakTable<Type, Delegate> NotificationCache
            = new ConditionalWeakTable<Type, Delegate>();

        public static Func<object, IRequest<TResponse>, CancellationToken, Task<TResponse>> GetRequestInvoker<TResponse>(Type requestType)
        {
            var invokersByRequest = RequestCache.GetOrCreateValue(typeof(TResponse));
            return (Func<object, IRequest<TResponse>, CancellationToken, Task<TResponse>>)invokersByRequest.GetValue(
                requestType,
                _ => CreateRequestInvoker<TResponse>(requestType));
        }

        public static Func<object, INotification, CancellationToken, Task> GetNotificationInvoker(Type notificationType)
        {
            return (Func<object, INotification, CancellationToken, Task>)NotificationCache.GetValue(
                notificationType,
                CreateNotificationInvoker);
        }

        private static Delegate CreateRequestInvoker<TResponse>(Type requestType)
        {
            var invokerType = typeof(RequestInvoker<,>).MakeGenericType(requestType, typeof(TResponse));
            var method = invokerType.GetMethod(nameof(RequestInvoker<IRequest<TResponse>, TResponse>.Invoke));
            return method.CreateDelegate(typeof(Func<object, IRequest<TResponse>, CancellationToken, Task<TResponse>>));
        }

        private static Delegate CreateNotificationInvoker(Type notificationType)
        {
            var invokerType = typeof(NotificationInvoker<>).MakeGenericType(notificationType);
            var method = invokerType.GetMethod(nameof(NotificationInvoker<INotification>.Invoke));
            return method.CreateDelegate(typeof(Func<object, INotification, CancellationToken, Task>));
        }
    }
}
