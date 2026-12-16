using System;

namespace NuciLog.Core.IntegrationTests.Helpers
{
    internal sealed class CapturingLogger : Logger
    {
        private readonly LogLevel minimumLevel;

        public CapturingLogger()
            : this(LogLevel.Verbose) { }

        public CapturingLogger(LogLevel minimumLevel)
            => this.minimumLevel = minimumLevel;

        public string LastLogLine { get; private set; } = string.Empty;

        public LogLevel LastLogLevel { get; private set; }

        public int WriteCount { get; private set; }

        protected override void WriteLog(LogLevel level, Func<string> logMessage)
        {
            if (level > minimumLevel)
            {
                return;
            }

            WriteCount += 1;
            LastLogLevel = level;
            LastLogLine = logMessage();
        }
    }
}
