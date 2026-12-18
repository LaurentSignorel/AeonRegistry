using System;
using AeonRegistry.AeonRegistryAPI.Models.Response;
using AeonRegistry.AeonRegistryAPI.Services.Interfaces;

namespace AeonRegistry.AeonRegistryAPI.Services;

public class ArtifactService(ApplicationDbContext context) : IArtifactService
{
    public async Task<IEnumerable<PublicArtifactResponse>> GetAllArtifactsAsync(CancellationToken ct)
    {
        return await context.Artifacts
            .AsNoTracking()
            .Include(a => a.Site)
            .Include(a => a.MediaFiles)
            .Select(a => new PublicArtifactResponse
            {
                Id = a.Id,
                Name = a.Name,
                Description = a.Description,
                PublicNarrative = a.PublicNarrative,
                DateDiscovered = a.DateDiscovered,
                Type = a.Type,
                SiteId = a.SiteId,
                SiteName = a.Site!.Name,
                PrimaryMediaFileUrl = a.MediaFiles
                    .Where(m => m.IsPrimary)
                    .Select(m => $"/api/public/artifacts/images/{m.Id}")
                    .FirstOrDefault()
            })
            .ToListAsync(ct);
    }
}
