using JetBrains.Annotations;

namespace Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Outputs.Services
{
    [PublicAPI]
    public interface ITaskOutputService
    {
        void FailTask();
        void SucceedTask();
    }
}