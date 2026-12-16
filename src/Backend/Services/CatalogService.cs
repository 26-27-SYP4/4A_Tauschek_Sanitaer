using Heizungskonfigurator.Context;
using Heizungskonfigurator.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class CatalogService : ICatalogService
{
    private readonly HeizungskonfiguratorContext _db;

    public CatalogService(HeizungskonfiguratorContext db)
    {
        _db = db;
    }

    public async Task<CatalogVersion?> GetPublishedVersionAsync()
    {
        return await _db.CatalogVersions
            .Where(v => v.Status == "Published")
            .OrderByDescending(v => v.VersionNumber)
            .FirstOrDefaultAsync();
    }
}
