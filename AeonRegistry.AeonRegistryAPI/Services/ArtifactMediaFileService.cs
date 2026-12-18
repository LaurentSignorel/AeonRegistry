using System;
using AeonRegistry.AeonRegistryAPI.Services.Interfaces;

namespace AeonRegistry.AeonRegistryAPI.Services;

public class ArtifactMediaFileService(ApplicationDbContext context) : IArtifactMediaFileService
{
    public async Task<ArtifactMediaFile?> CreateArtifactMediaFileAsync(
        int artifactId,
        IFormFile formFile,
        bool isPrimary,
        CancellationToken ct)
    {
        var artifact = await context.Artifacts.FindAsync([artifactId, ct], cancellationToken: ct);
        if(artifact is null)
        {
            return null;
        }

        if (formFile is null || formFile.Length == 0)
        {
            throw new ArgumentNullException("File is null or empty");
        }

        if (isPrimary)
        {
            var existingPrimary = await context.ArtifactMediaFiles
                .Where(amf => amf.ArtifactId == artifactId && amf.IsPrimary)
                .ToListAsync(ct);

            foreach (var mediaFile in existingPrimary)
            {
                mediaFile.IsPrimary = false;
            }
        }

        using var ms = new MemoryStream();
        await formFile.CopyToAsync(ms, ct);
        var data = ms.ToArray();

        var newMediaFile = new ArtifactMediaFile
        {
            ArtifactId = artifactId,
            FileName = formFile.FileName,
            ContentType = formFile.ContentType,
            Data = data,
            IsPrimary = isPrimary
        };

        await context.AddAsync(newMediaFile, ct);
        await context.SaveChangesAsync(ct);
        
        return newMediaFile;
    }
}
