using System;

namespace AeonRegistry.AeonRegistryAPI.Services.Interfaces;

public interface IArtifactMediaFileService
{
    Task<ArtifactMediaFile?> CreateArtifactMediaFileAsync(int id, IFormFile formFile, bool isPrimary, CancellationToken ct);
}
