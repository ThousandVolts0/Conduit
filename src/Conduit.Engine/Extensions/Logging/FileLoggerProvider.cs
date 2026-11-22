using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Conduit.Engine.Extensions.Logging
{
    public class FileLoggerProvider : ILoggerProvider, ISupportExternalScope
    {
        private readonly ConcurrentDictionary<string, FileLogger> _loggers = new();
        private readonly IOptionsMonitor<FileLoggerOptions> _options;
        private readonly StreamWriter _writer;
        private IExternalScopeProvider _scopeProvider = new LoggerExternalScopeProvider();

        public FileLoggerProvider(IOptionsMonitor<FileLoggerOptions> options)
        {
            _options = options;
            _writer = new(options.CurrentValue.Path, true);
        }

        public ILogger CreateLogger(string categoryName)
        {
            return _loggers.TryGetValue(categoryName, out FileLogger? logger) ?
              logger :
              _loggers.GetOrAdd(categoryName, new FileLogger(categoryName, _writer, _options.CurrentValue, _scopeProvider));
        }

        public void Dispose()
        {
            _writer.Dispose();
        }

        public void SetScopeProvider(IExternalScopeProvider scopeProvider)
        {
            _scopeProvider = scopeProvider;
        }
    }
}
