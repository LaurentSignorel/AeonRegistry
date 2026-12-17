using System;
using AeonRegistry.AeonRegistryAPI.Models.Response;
using AeonRegistry.AeonRegistryAPI.Services.Interfaces;

namespace AeonRegistry.AeonRegistryAPI.Services;

public class SiteService(
    ApplicationDbContext context,
    ILogger<SiteService> logger
    ) : ISiteService
{
    public async Task<IEnumerable<PublicSiteResponse>> GetAllPublicSitesAsync(CancellationToken ct)
    {
        logger.LogInformation("Retrieving all public sites from the database.");
        return await context.Sites
            .AsNoTracking()
            .Select(s => new PublicSiteResponse
            {
                Id = s.Id,
                Name = s.Name!,
                Location = s.Location,
                Coordinates = s.Coordinates,
                Latitude = s.Latitude,
                Longitude = s.Longitude,
                PublicNarrative = s.PublicNarrative
            })
            .ToListAsync(ct);
    }

    public async Task<PublicSiteResponse?> GetPublicSiteByIdAsync(int id, CancellationToken ct)
    {
        return await context.Sites
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new PublicSiteResponse
            {
                Id = s.Id,
                Name = s.Name!,
                Location = s.Location,
                Coordinates = s.Coordinates,
                Latitude = s.Latitude,
                Longitude = s.Longitude,
                Description = s.Description,
                PublicNarrative = s.PublicNarrative
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IEnumerable<PrivateSiteResponse>> GetAllPrivateSitesAsync(CancellationToken ct)
    {
        logger.LogInformation("Retrieving all private sites from the database.");
        return await context.Sites
            .AsNoTracking()
            .Select(s => new PrivateSiteResponse
            {
                Id = s.Id,
                Name = s.Name!,
                Location = s.Location,
                Coordinates = s.Coordinates,
                Latitude = s.Latitude,
                Longitude = s.Longitude,
                Description = s.Description,
                PublicNarrative = s.PublicNarrative,
                AeonNarrative = s.AeonNarrative
            })
            .ToListAsync(ct);
    }

    public async Task<PrivateSiteResponse?> GetPrivateSiteByIdAsync(int id, CancellationToken ct)
    {
        return await context.Sites
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new PrivateSiteResponse
            {
                Id = s.Id,
                Name = s.Name!,
                Location = s.Location,
                Coordinates = s.Coordinates,
                Latitude = s.Latitude,
                Longitude = s.Longitude,
                Description = s.Description,
                PublicNarrative = s.PublicNarrative,
                AeonNarrative = s.AeonNarrative
            })
            .FirstOrDefaultAsync(ct);
    }
}
