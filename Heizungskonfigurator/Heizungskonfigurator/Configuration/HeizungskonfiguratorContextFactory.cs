using Heizungskonfigurator.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Heizungskonfigurator.Configuration;

public sealed class HeizungskonfiguratorContextFactory
    : IDesignTimeDbContextFactory<HeizungskonfiguratorContext>
{
    public HeizungskonfiguratorContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("HEIZUNGSKONFIGURATOR_ORACLE")
            ?? throw new InvalidOperationException(
                "Die Umgebungsvariable HEIZUNGSKONFIGURATOR_ORACLE ist nicht gesetzt. " +
                "Bitte den Oracle-Connectionstring vor EF-Core-Migrationsbefehlen setzen.");

        var options = new DbContextOptionsBuilder<HeizungskonfiguratorContext>()
            .UseOracle(connectionString)
            .Options;

        return new HeizungskonfiguratorContext(options);
    }
}
