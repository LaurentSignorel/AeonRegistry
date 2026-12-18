using System;
using AeonRegistry.AeonRegistryAPI.Models.Request;
using AeonRegistry.AeonRegistryAPI.Models.Response;

namespace AeonRegistry.AeonRegistryAPI.Services.Interfaces;

public interface ISiteService
{
    Task<IEnumerable<PublicSiteResponse>> GetAllPublicSitesAsync(CancellationToken ct);
    Task<PublicSiteResponse?> GetPublicSiteByIdAsync(int id, CancellationToken ct);
    Task<IEnumerable<PrivateSiteResponse>> GetAllPrivateSitesAsync(CancellationToken ct);
    Task<PrivateSiteResponse?> GetPrivateSiteByIdAsync(int id, CancellationToken ct);
    Task<PrivateSiteResponse> CreateSiteAsync(CreateSiteRequest request, CancellationToken ct);
    Task<bool> UpdateSiteAsync(int id, UpdateSiteRequest request, CancellationToken ct);
    Task<bool> DeleteSiteAsync(int id, CancellationToken ct);
}
