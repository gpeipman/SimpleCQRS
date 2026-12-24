using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace SimpleCQRS.Tests.Dispacther
{
    internal sealed class CapturingLogger : ILogger<Dispatcher>
    {
        public List<Exception> Errors { get; } = new List<Exception>();

        public IDisposable BeginScope<TState>(TState state) => NullScope.Instance;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception exception,
            Func<TState, Exception, string> formatter)
        {
            if (logLevel == LogLevel.Error)
            {
                Errors.Add(exception);
            }
        }

        private sealed class NullScope : IDisposable
        {
            public static readonly NullScope Instance = new NullScope();
            public void Dispose() { }
        }
    }
}
