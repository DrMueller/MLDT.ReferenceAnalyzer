using Microsoft.CodeAnalysis;

namespace Mmu.Mldt.ReferenceAnalyzer.Areas.References.Models
{
    public record SingleUsingReference(INamedTypeSymbol SourceType);
}