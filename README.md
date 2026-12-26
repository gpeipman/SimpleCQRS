# SimpleCQRS

SimpleCQRS is a small CQRS library for .NET. It provides request/response dispatching, 
pipeline behaviors, and in-process notifications using 
`Microsoft.Extensions.DependencyInjection`.

**NB!** Also available as NuGet package: https://www.nuget.org/packages/Gpf.SimpleCQRS

## Features

- Request/handler dispatch with `IDispatcher.Dispatch(...)`
- Pipeline behaviors via `IPipelineHandler<TRequest, TResponse>`
- Notifications published during request handling via `IDispatcher.Publish(...)`
- Handler registration helpers with `AddDispatcher()`

## Registration

Register SimpleCQRS and scan assemblies for request/notification handlers:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SimpleCQRS;

var services = new ServiceCollection();

services.AddDispatcher(); // scans entry and calling assembly
// or: services.AddDispatcher(new[] { typeof(MyHandler).Assembly });

var provider = services.BuildServiceProvider();
using var scope = provider.CreateScope();
var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();
```

`AddDispatcher()` registers `IDispatcher`, the built-in request dispatcher, and discovered `IRequestHandler<,>` / `INotificationHandler<>` implementations.

## 1. Request dispatch and handler

Define a request and its handler:

```csharp
using System.Threading;
using System.Threading.Tasks;
using SimpleCQRS;

public sealed class GetGreetingRequest : IRequest<string>
{
    public string Name { get; set; } = "";
}

public sealed class GetGreetingRequestHandler : IRequestHandler<GetGreetingRequest, string>
{
    public Task<string> Handle(GetGreetingRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult($"Hello, {request.Name}!");
    }
}
```

Dispatch the request:

```csharp
var response = await dispatcher.Dispatch(new GetGreetingRequest { Name = "World" });

Console.WriteLine(response); // Hello, World!
```

## 2. Pipeline

Pipeline handlers wrap request execution. They can run logic before/after the next step and can short-circuit execution.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SimpleCQRS;

public sealed class LoggingPipeline<TRequest, TResponse> : IPipelineHandler<TRequest, TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        Func<Task<TResponse>> next,
        CancellationToken cancellationToken)
    {
        Console.WriteLine($"Before: {typeof(TRequest).Name}");

        var response = await next();

        Console.WriteLine($"After: {typeof(TRequest).Name}");
        return response;
    }
}
```

Register pipeline handlers in DI (pipelines are not auto-registered by `AddDispatcher()`):

```csharp
services.AddDispatcher();
services.AddScoped(typeof(IPipelineHandler<,>), typeof(LoggingPipeline<,>));
// or register a specific pipeline:
// services.AddScoped<IPipelineHandler<GetGreetingRequest, string>, LoggingPipeline<GetGreetingRequest, string>>();
```

When a request is dispatched, registered pipelines run around the request handler.

## 3. Notification

Notifications are in-process messages published through `IDispatcher.Publish(...)`.
They can only be published during an active `Dispatch(...)` call. Published notifications are processed after the request handler completes.

Define a notification and handler:

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SimpleCQRS;

public sealed class GreetingCreatedNotification : INotification
{
    public string Name { get; set; } = "";
}

public sealed class GreetingCreatedNotificationHandler : INotificationHandler<GreetingCreatedNotification>
{
    public Task Handle(GreetingCreatedNotification notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"Greeting created for {notification.Name}");
        return Task.CompletedTask;
    }
}
```

Publish a notification from a request handler:

```csharp
public sealed class CreateGreetingRequest : IRequest<string>
{
    public string Name { get; set; } = "";
}

public sealed class CreateGreetingRequestHandler : IRequestHandler<CreateGreetingRequest, string>
{
    private readonly IDispatcher _dispatcher;

    public CreateGreetingRequestHandler(IDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    public async Task<string> Handle(CreateGreetingRequest request, CancellationToken cancellationToken)
    {
        await _dispatcher.Publish(new GreetingCreatedNotification { Name = request.Name }, cancellationToken);

        return $"Hello, {request.Name}!";
    }
}
```

Dispatching `CreateGreetingRequest` executes the request handler first, then processes queued notifications.

## Notes

- `Dispatch` throws if no matching request handler is registered.
- Notification processing throws if no handler is registered for a published notification type.
- `Publish` throws if called outside an active dispatch.
- If a request handler fails, queued notifications from that dispatch are discarded.
