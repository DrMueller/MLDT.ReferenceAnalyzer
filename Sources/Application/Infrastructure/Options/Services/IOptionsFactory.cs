using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.LanguageExtensions.Types.Maybes;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Options.Models;

namespace Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Options.Services
{
    public interface IOptionsFactory
    {
        Maybe<ToolOptions> TryCreating(string[] args);
    }
}