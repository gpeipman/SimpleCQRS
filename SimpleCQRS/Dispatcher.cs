using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace SimpleCQRS
{
    public class Dispatcher : IDispatcher
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ConcurrentBag<INotification> _notifications;

        public Dispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _notifications = new ConcurrentBag<INotification>();
        }

        public async Task<TResponse> Dispatch<TResponse>(IRequest<TResponse> request)
        {
            var pipelines = _serviceProvider.GetServices<IPipelineHandler<IRequest<TResponse>, TResponse>>();
            var requestDispatcher = _serviceProvider.GetRequiredService<IRequestDispatcher>();
            var handler = requestDispatcher.GetHandler(request);
            var invoker = HandlerInvokers.GetRequestInvoker<TResponse>(request.GetType());

            var pipelineDispatcher = new PipelineDispatcher<IRequest<TResponse>, TResponse>(
                pipelines,
                pipelineRequest => invoker(handler, pipelineRequest));
            var result = await pipelineDispatcher.Execute(request);

            await ProcessNotifications();

            return result;
        }

        public Task Publish<TNotification>(TNotification notification) where TNotification : INotification
        {
            _notifications.Add(notification);
            return Task.CompletedTask;
        }

        private async Task ProcessNotifications()
        {
            var logger = _serviceProvider.GetService<ILogger<Dispatcher>>();

            while (_notifications.TryTake(out var notification))
            {
                var handlerType = typeof(INotificationHandler<>).MakeGenericType(notification.GetType());
                var handlers = _serviceProvider.GetServices(handlerType);
                var invoker = HandlerInvokers.GetNotificationInvoker(notification.GetType());

                foreach (var handler in handlers)
                {
                    try
                    {
                        await invoker(handler, notification);
                    }
                    catch (Exception ex)
                    {
                        logger?.LogError(
                            ex,
                            "Notification handler {HandlerType} failed for notification {NotificationType}",
                            handler?.GetType().FullName,
                            notification.GetType().FullName);
                    }
                }
            }
        }
    }
}
