using System;
using AeonRegistry.AeonRegistryAPI.Filters;
using AeonRegistry.AeonRegistryAPI.Models.Response;
using AeonRegistry.AeonRegistryAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AeonRegistry.AeonRegistryAPI.Endpoints.Artifacts;

public static class ArtifactEndpoints
{
    public static void MapArtifactEndpoints(this IEndpointRouteBuilder route)
    {
        var publicGroup = route.MapGroup("/api/public/artifacts")
            .AllowAnonymous()
            .AddEndpointFilter<ExceptionHandlingFilter>()
            .WithTags("Artifacts");
        
        publicGroup.MapGet("/", GetAllArtifacts)
            .WithName(nameof(GetAllArtifacts))
            .Produces<IEnumerable<PublicArtifactResponse>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithSummary("Get All Artifacts (Public)")
            .WithDescription("Retrieves all public artifact records.");
    }

    private static async Task<Results<Ok<IEnumerable<PublicArtifactResponse>>, NotFound>> GetAllArtifacts(
        IArtifactService service,
        CancellationToken ct)
    {
        var artifacts = await service.GetAllArtifactsAsync(ct);
        if (artifacts == null || !artifacts.Any())
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(artifacts);
    }
}