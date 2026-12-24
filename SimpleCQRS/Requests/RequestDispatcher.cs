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
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));
            var handlerObject = _serviceProvider.GetRequiredService(handlerType);

            return handlerObject;
        }

        //public Task<TResponse> Dispatch<TResponse>(IRequest<TResponse> request)
        //{
        //    var handler = GetHandler(request);
        //    var invoker = HandlerInvokers.GetRequestInvoker<TResponse>(request.GetType());
        //    return invoker(handler, request);
        //}
    }
}
