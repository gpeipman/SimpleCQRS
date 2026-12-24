using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace SimpleCQRS
{
    internal class RequestDispatcher : IRequestDispatcher
    {
        private readonly IServiceProvider _serviceProvider;

        public RequestDispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public object GetHandler<TResponse>(IRequest<TResponse> request)
        {
            var requestType = request.GetType();
            if (!typeof(IRequest<TResponse>).IsAssignableFrom(requestType))
            {
                throw new InvalidOperationException(
                    $"Request {requestType.FullName} does not implement IRequest<{typeof(TResponse).FullName}>.");
            }

            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));
            var handler = _serviceProvider.GetService(handlerType);
            if (handler is null)
            {
                throw new InvalidOperationException(
                    $"No request handler registered for {requestType.FullName} with response {typeof(TResponse).FullName}.");
            }

            return handler;
        }

        //public Task<TResponse> Dispatch<TResponse>(IRequest<TResponse> request)
        //{
        //    var handler = GetHandler(request);
        //    var invoker = HandlerInvokers.GetRequestInvoker<TResponse>(request.GetType());
        //    return invoker(handler, request);
        //}
    }
}
