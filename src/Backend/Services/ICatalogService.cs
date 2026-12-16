using Heizungskonfigurator.Entities;

namespace Backend.Services;

public interface ICatalogService
{
    Task<CatalogVersion?> GetPublishedVersionAsync();
}
