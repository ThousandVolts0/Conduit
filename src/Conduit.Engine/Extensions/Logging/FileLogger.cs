using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Conduit.Engine.Extensions.Logging
{
    internal sealed class FileLogger : ILogger
    {
        private readonly string _categoryName;
        private readonly FileLoggerOptions _options;
        private readonly IExternalScopeProvider _scopeProvider;
        private readonly StreamWriter _writer;
        public FileLogger(string name, StreamWriter writer, FileLoggerOptions options, IExternalScopeProvider scopeProvider)
        {
            ArgumentNullException.ThrowIfNull(name);

            _categoryName = name;
            _writer = writer;
            _options = options;
            _scopeProvider = scopeProvider;
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        {
            return _scopeProvider.Push(state);
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel != LogLevel.None;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            ArgumentNullException.ThrowIfNull(formatter);

            string message = formatter(state, exception);

            _writer.Write($"[{logLevel}] [{_categoryName}] ");

            _scopeProvider.ForEachScope(
                (scope, state) =>
                {
                    _writer.Write($"[{scope}] ");
                }, state);

            _writer.WriteLine(message);
        }
    }
}
