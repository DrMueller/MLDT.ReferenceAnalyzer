using System.Text.Json;
using Mmu.Mldt.ReferenceAnalyzer.Areas.References.Models;
using Mmu.Mldt.ReferenceAnalyzer.Infrastructure.Options.Models;
using Spectre.Console;

namespace Mmu.Mldt.ReferenceAnalyzer.Areas.AnalysisOutput.Services.Implementation
{
    public class AnalysisOutputWriter : IAnalysisOutputWriter
    {
        public async Task WriteAsync(OutputFormat format, IReadOnlyCollection<SingleUsingReference> typeReferences)
        {
            switch (format)
            {
                case OutputFormat.Json:
                    await WriteJsonAsync(typeReferences);
                    break;
                case OutputFormat.Table:
                    await WriteTableAsync(typeReferences);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(format), format, null);
            }
        }

        private static Task WriteJsonAsync(IReadOnlyCollection<SingleUsingReference> typeReferences)
        {
            var json = JsonSerializer.Serialize(typeReferences, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine(json);
            return Task.CompletedTask;
        }

        private static Task WriteTableAsync(IReadOnlyCollection<SingleUsingReference> usingRefs)
        {
            var table = new Table();
            table.AddColumn("Source");
            var sortedUsings = usingRefs.OrderBy(u => u.SourceType.Name, StringComparer.OrdinalIgnoreCase).ToArray();

            foreach (var line in sortedUsings)
            {
                table.AddRow(line.SourceType.Name);
            }

            AnsiConsole.Write(table);

            return Task.CompletedTask;
        }
    }
}