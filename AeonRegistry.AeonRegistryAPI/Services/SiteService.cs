using System;
using AeonRegistry.AeonRegistryAPI.Models.Request;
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

    public async Task<PrivateSiteResponse> CreateSiteAsync(CreateSiteRequest request, CancellationToken ct)
    {
        var site = new Site
        {
            Name = request.Name,
            Location = request.Location,
            Coordinates = request.Coordinates,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Description = request.Description,
            PublicNarrative = request.PublicNarrative,
            AeonNarrative = request.AeonNarrative
        };

        await context.Sites.AddAsync(site, ct);
        await context.SaveChangesAsync(ct);
        
        return new PrivateSiteResponse
        {
            Id = site.Id,
            Name = site.Name,
            Location = site.Location,
            Coordinates = site.Coordinates,
            Latitude = site.Latitude,
            Longitude = site.Longitude,
            Description = site.Description,
            PublicNarrative = site.PublicNarrative,
            AeonNarrative = site.AeonNarrative
        };
    }

    public async Task<bool> UpdateSiteAsync(int id, UpdateSiteRequest request, CancellationToken ct)
    {
        var site = await context.Sites.FindAsync([id, ct], cancellationToken: ct);
        if (site is null)
        {
            logger.LogWarning("Site with ID {SiteId} not found for update.", id);
            return false;
        }
        
        site.Name = request.Name;
        site.Location = request.Location;
        site.Coordinates = request.Coordinates;
        site.Latitude = request.Latitude;
        site.Longitude = request.Longitude;
        site.Description = request.Description;
        site.PublicNarrative = request.PublicNarrative;
        site.AeonNarrative = request.AeonNarrative;

        await context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteSiteAsync(int id, CancellationToken ct)
    {
        var site = await context.Sites.FindAsync([id, ct], cancellationToken: ct);
        if (site is null)
        {
            logger.LogWarning("Site with ID {SiteId} not found for deletion.", id);
            return false;
        }

        context.Sites.Remove(site);
        await context.SaveChangesAsync(ct);
        return true;
    }
}
