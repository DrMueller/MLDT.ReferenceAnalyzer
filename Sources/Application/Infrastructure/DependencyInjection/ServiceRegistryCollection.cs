using JetBrains.Annotations;
using Lamar;

namespace Mmu.Mldt.ReferenceAnalyzer.Infrastructure.DependencyInjection
{
    [UsedImplicitly]
    public class ServiceRegistryCollection : ServiceRegistry
    {
        public ServiceRegistryCollection()
        {
            Scan(scanner =>
            {
                scanner.AssemblyContainingType<ServiceRegistryCollection>();
                scanner.WithDefaultConventions();
            });
        }
    }
}