using JetBrains.Annotations;

namespace Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Logging.Services;

[PublicAPI]
public interface ILoggingService
{
    void LogDebug(string message);
    void LogError(string message);
    void LogException(Exception ex);
    void LogInfo(string message);
}