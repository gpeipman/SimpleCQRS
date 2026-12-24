using System;
using System.Collections.Concurrent;
using System.Reflection;
using System.Threading.Tasks;

namespace SimpleCQRS
{
    internal static class HandlerInvokers
    {
        private static class RequestInvoker<TRequest, TResponse> where TRequest : IRequest<TResponse>
        {
            public static Task<TResponse> Invoke(object handler, IRequest<TResponse> request)
            {
                return ((IRequestHandler<TRequest, TResponse>)handler).Handle((TRequest)request);
            }
        }

        private static class NotificationInvoker<TNotification> where TNotification : INotification
        {
            public static Task Invoke(object handler, INotification notification)
            {
                return ((INotificationHandler<TNotification>)handler).Handle((TNotification)notification);
            }
        }

        private static readonly ConcurrentDictionary<(Type RequestType, Type ResponseType), Delegate> RequestCache
            = new ConcurrentDictionary<(Type, Type), Delegate>();

        private static readonly ConcurrentDictionary<Type, Delegate> NotificationCache
            = new ConcurrentDictionary<Type, Delegate>();

        public static Func<object, IRequest<TResponse>, Task<TResponse>> GetRequestInvoker<TResponse>(Type requestType)
        {
            return (Func<object, IRequest<TResponse>, Task<TResponse>>)RequestCache.GetOrAdd(
                (requestType, typeof(TResponse)),
                key => CreateRequestInvoker<TResponse>(key.RequestType));
        }

        public static Func<object, INotification, Task> GetNotificationInvoker(Type notificationType)
        {
            return (Func<object, INotification, Task>)NotificationCache.GetOrAdd(
                notificationType,
                CreateNotificationInvoker);
        }

        private static Delegate CreateRequestInvoker<TResponse>(Type requestType)
        {
            var invokerType = typeof(RequestInvoker<,>).MakeGenericType(requestType, typeof(TResponse));
            var method = invokerType.GetMethod(nameof(RequestInvoker<IRequest<TResponse>, TResponse>.Invoke));
            return method.CreateDelegate(typeof(Func<object, IRequest<TResponse>, Task<TResponse>>));
        }

        private static Delegate CreateNotificationInvoker(Type notificationType)
        {
            var invokerType = typeof(NotificationInvoker<>).MakeGenericType(notificationType);
            var method = invokerType.GetMethod(nameof(NotificationInvoker<INotification>.Invoke));
            return method.CreateDelegate(typeof(Func<object, INotification, Task>));
        }
    }
}
