using CommandLine;
using JetBrains.Annotations;

namespace Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Options.Models
{
    [PublicAPI]
    public class ToolOptions
    {
        [Option('s', "solution-path", HelpText = "Path to the solution file.", Required = true)]
        public string SolutionPath { get; set; } = default!;

        [Option('f', "output-format",
            Default = OutputFormat.Table,
            HelpText = "Output format (Table, Json).")]
        public OutputFormat OutputFormat { get; set; }
    }
}