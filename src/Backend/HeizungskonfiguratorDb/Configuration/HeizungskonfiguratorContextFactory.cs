using Heizungskonfigurator.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Heizungskonfigurator.Configuration;

public sealed class HeizungskonfiguratorContextFactory
    : IDesignTimeDbContextFactory<HeizungskonfiguratorContext>
{
    public HeizungskonfiguratorContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .Build();

        var options = new DbContextOptionsBuilder<HeizungskonfiguratorContext>();
        HeizungskonfiguratorContext.ConfigureOracle(options, configuration);
        return new HeizungskonfiguratorContext(options.Options);
    }
}
