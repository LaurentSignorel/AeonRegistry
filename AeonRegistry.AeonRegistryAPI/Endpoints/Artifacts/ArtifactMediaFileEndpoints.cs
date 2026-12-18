using System;
using AeonRegistry.AeonRegistryAPI.Filters;
using AeonRegistry.AeonRegistryAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AeonRegistry.AeonRegistryAPI.Endpoints.Artifacts;

public static class ArtifactMediaFileEndpoints
{

    public static IEndpointRouteBuilder MapArtifactMediaFileEndpoints(this IEndpointRouteBuilder route)
    {
        var publicGroup = route.MapGroup("/api/public/artifacts/images")
            .AllowAnonymous()
            .WithTags("Artifact Media files")
            .AddEndpointFilter<ExceptionHandlingFilter>();

        publicGroup.MapGet("/{id:int}", GetAtricaftMediaFile)
            .WithName(nameof(GetAtricaftMediaFile))
            .Produces<FileContentHttpResult>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithSummary("Get and artifact media file")
            .WithDescription("Retrieve the binary image for an artifact");

        var privateGroup = route.MapGroup("api/private/artifacts/{artifactId:int}/images")
            .RequireAuthorization()
            .WithTags("Artifact Media (private)");

        privateGroup.MapPost("/", CreateArtifactMediaFile)
            .DisableAntiforgery()
            .WithName(nameof(CreateArtifactMediaFile))
            .Accepts<IFormFile>("multipart/form-data")
            .Produces(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithSummary("Upload artifact media file (private)")
            .WithDescription("Upload an image or a file for an artifact");

        return route;
    }
    private static async Task<Results<FileContentHttpResult, NotFound>> GetAtricaftMediaFile(
        int id,
        ApplicationDbContext context,
        HttpResponse response,
        CancellationToken ct
    )
    {
        var image = await context.ArtifactMediaFiles
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id);

        if (image is null || image.Data.Length == 0)
        {
            return TypedResults.NotFound();
        }

        response.Headers.CacheControl = "public,max-age=86400";

        return TypedResults.File(image.Data, image.ContentType);
    }

    private static async Task<Results<Created, NotFound, BadRequest>> CreateArtifactMediaFile(
        int artifactId,
        IFormFile formFile,
        bool isPrimary,
        IArtifactMediaFileService service,
        CancellationToken ct
    )
    {
        if(formFile is null)
        {
            return TypedResults.BadRequest();
        }

        var mediaFile = await service.CreateArtifactMediaFileAsync(
            artifactId,
            formFile,
            isPrimary,
            ct
        );

        if (mediaFile is null)
        {
            return TypedResults.NotFound();
        }

        var location = $"/api/public/artifacts/images/{mediaFile.Id}";

        return TypedResults.Created(location);
    }
}
