using CommandLine;
using JetBrains.Annotations;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.LanguageExtensions.Types.Maybes;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.LanguageExtensions.Types.Maybes.Implementation;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Logging.Services;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Options.Models;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Options.Services.Servants;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Outputs.Services;

namespace Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Options.Services.Implementation
{
    [UsedImplicitly]
    public class OptionsFactory(
        ILoggingService logger,
        IOptionsMarkdownTableFactory tableFactory,
        ITaskOutputService taskOutputService) : IOptionsFactory
    {
        public Maybe<ToolOptions> TryCreating(string[] args)
        {
            var result = Parser.Default.ParseArguments<ToolOptions>(args);

            if (result.Errors.Any())
            {
                var errorMessages = string.Join(Environment.NewLine, result.Errors.Select(f => f.ToString()));
                logger.LogError("Could not parse options: " + errorMessages);

                taskOutputService.FailTask();

                return None.Value;
            }

            tableFactory.CreateTable();
            LogOptions(result.Value);

            return result.Value;
        }

        private void LogOptions(ToolOptions options)
        {
            logger.LogDebug("SolutionPath: " + options.SolutionPath);
        }
    }
}