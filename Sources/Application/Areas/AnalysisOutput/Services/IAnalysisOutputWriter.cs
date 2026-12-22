using Mmu.Mldt.ReferenceAnalyzer.Areas.References.Models;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Options.Models;

namespace Mmu.Mldt.ReferenceAnalyzer.Areas.AnalysisOutput.Services
{
    public interface IAnalysisOutputWriter
    {
        Task WriteAsync(OutputFormat format, IReadOnlyCollection<SingleUsingReference> typeReferences);
    }
}