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
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("HeizungskonfiguratorOracle")
            ?? throw new InvalidOperationException(
                "Der ConnectionString 'HeizungskonfiguratorOracle' fehlt in appsettings.json.");

        var options = new DbContextOptionsBuilder<HeizungskonfiguratorContext>()
            .UseOracle(connectionString)
            .Options;

        return new HeizungskonfiguratorContext(options);
    }
}
