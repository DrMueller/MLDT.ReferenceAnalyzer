using JetBrains.Annotations;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.LanguageExtensions.Types.Maybes.Implementation;

namespace Mmu.Mldt.ReferenceAnalyzer.Infrastructure.LanguageExtensions.Types.Maybes
{
    [PublicAPI]
    public static class MaybeFactory
    {
        public static Maybe<T> CreateFromNullable<T>(T? possiblyNull)
        {
            return possiblyNull == null ? None.Value : possiblyNull;
        }
    }
}