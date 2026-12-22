using Mmu.Mldt.ReferenceAnalyzer.Areas.References.Models;

namespace Mmu.Mldt.ReferenceAnalyzer.Areas.References.Services
{
    public interface ISolutionAnalyzer
    {
        Task<IReadOnlyCollection<SingleUsingReference>> AnalyzeAsync(string solutionPath);
    }
}