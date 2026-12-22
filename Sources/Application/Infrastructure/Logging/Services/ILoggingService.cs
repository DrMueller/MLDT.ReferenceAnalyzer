using JetBrains.Annotations;

namespace Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Logging.Services
{
    [PublicAPI]
    public interface ILoggingService
    {
        void LogDebug(string message);
        void LogException(Exception ex);
        void LogError(string message);
        void LogInfo(string message);
    }
}