using JetBrains.Annotations;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Logging.Models;

namespace Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Logging.Services.Implementation
{
    [UsedImplicitly]
    public class LoggingService : ILoggingService
    {
        private static readonly IDictionary<LogLevel, string> PrefixMap = new Dictionary<LogLevel, string>
        {
            { LogLevel.Debug, "##vso[task.debug]" },
            { LogLevel.Info, string.Empty },
            { LogLevel.Warning, "##vso[task.issue type=warning;]" },
            { LogLevel.Error, "##vso[task.issue type=error;]" }
        };

        public void LogDebug(string message)
        {
            Log(LogLevel.Debug, message);
        }

        public void LogError(string message)
        {
            Log(LogLevel.Error, message);
        }

        public void LogException(Exception ex)
        {
            var msg = $"{ex.Message};{ex.StackTrace}";
            LogError(msg);
        }

        public void LogInfo(string message)
        {
            Log(LogLevel.Info, message);
        }

        private static void Log(LogLevel level, string message)
        {
            var azureDevOpsPrefix = PrefixMap[level];
            Console.WriteLine($"{azureDevOpsPrefix}{message}");
        }
    }
}