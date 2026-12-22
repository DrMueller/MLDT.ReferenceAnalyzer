using Mmu.Mldt.ReferenceAnalyzer.Areas.AnalysisOutput.Services;
using Mmu.Mldt.ReferenceAnalyzer.Areas.References.Services;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.DependencyInjection;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.LanguageExtensions.Types.Maybes;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Options.Services;

namespace Mmu.Mldt.ReferenceAnalyzer
{
    public static class Program
    {
        public static async Task Main(string[] args)
        {
            var container = ContainerFactory.Create();

            var optionsFactory = container.GetInstance<IOptionsFactory>();
            await optionsFactory
                .TryCreating(args)
                .WhenSomeAsync(async opt =>
                {
                    var analyzer = container.GetInstance<ISolutionAnalyzer>();
                    var outputWriter = container.GetInstance<IAnalysisOutputWriter>();

                    var analysisResult = await analyzer.AnalyzeAsync(opt.SolutionPath);
                    await outputWriter.WriteAsync(opt.OutputFormat, analysisResult);
                });
        }
    }
}