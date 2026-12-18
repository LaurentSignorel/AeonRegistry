using System;
using AeonRegistry.AeonRegistryAPI.Models.Response;

namespace AeonRegistry.AeonRegistryAPI.Services.Interfaces;

public interface IArtifactService
{
    Task<IEnumerable<PublicArtifactResponse>> GetAllArtifactsAsync(CancellationToken ct);
}
