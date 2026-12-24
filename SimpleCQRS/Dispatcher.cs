using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace SimpleCQRS
{
    public class Dispatcher : IDispatcher
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<Dispatcher> _logger;
        private readonly ConcurrentQueue<INotification> _notifications;

        public Dispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _logger = serviceProvider.GetService<ILogger<Dispatcher>>();
            _notifications = new ConcurrentQueue<INotification>();
        }

        public async Task<TResponse> Dispatch<TResponse>(IRequest<TResponse> request)
        {
            if (request is null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var pipelines = _serviceProvider.GetServices<IPipelineHandler<IRequest<TResponse>, TResponse>>();
            var requestDispatcher = _serviceProvider.GetRequiredService<IRequestDispatcher>();
            var handler = requestDispatcher.GetHandler(request);
            var invoker = HandlerInvokers.GetRequestInvoker<TResponse>(request.GetType());

            var pipelineDispatcher = new PipelineDispatcher<IRequest<TResponse>, TResponse>(
                pipelines,
                pipelineRequest => invoker(handler, pipelineRequest));

            try
            {
                var result = await pipelineDispatcher.Execute(request).ConfigureAwait(false);

                await ProcessNotifications().ConfigureAwait(false);

                return result;
            }
            finally
            {
                // Tagastab järjekorra tühjaks iga kutse järel: edukal juhul on see juba tühi,
                // erandi korral visatakse kogutud notifikatsioonid ära ega leki järgmisse Dispatch-i.
                while (_notifications.TryDequeue(out _))
                {
                }
            }
        }

        public Task Publish<TNotification>(TNotification notification) where TNotification : INotification
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            _notifications.Enqueue(notification);
            return Task.CompletedTask;
        }

        private async Task ProcessNotifications()
        {
            while (_notifications.TryDequeue(out var notification))
            {
                var notificationType = notification.GetType();
                var handlerType = typeof(INotificationHandler<>).MakeGenericType(notificationType);
                var handlers = _serviceProvider.GetServices(handlerType).ToArray();

                if (handlers.Length == 0)
                {
                    throw new InvalidOperationException(
                        $"No notification handler registered for {notificationType.FullName}.");
                }

                var invoker = HandlerInvokers.GetNotificationInvoker(notificationType);

                foreach (var handler in handlers)
                {
                    try
                    {
                        await invoker(handler, notification).ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        _logger?.LogError(
                            ex,
                            "Notification handler {HandlerType} failed for notification {NotificationType}",
                            handler?.GetType().FullName,
                            notificationType.FullName);
                    }
                }
            }
        }
    }
}
