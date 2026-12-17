using System;
using AeonRegistry.AeonRegistryAPI.Models.Response;

namespace AeonRegistry.AeonRegistryAPI.Services.Interfaces;

public interface ISiteService
{
    Task<IEnumerable<PublicSiteResponse>> GetAllPublicSitesAsync(CancellationToken ct);
    Task<PublicSiteResponse?> GetPublicSiteByIdAsync(int id, CancellationToken ct);
}
