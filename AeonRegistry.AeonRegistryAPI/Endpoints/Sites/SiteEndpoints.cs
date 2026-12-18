using System;
using AeonRegistry.AeonRegistryAPI.Models.Request;
using AeonRegistry.AeonRegistryAPI.Models.Response;
using AeonRegistry.AeonRegistryAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AeonRegistry.AeonRegistryAPI.Endpoints.Sites;

public static class SiteEndpoints
{
    //Enpoints groups
    public static IEndpointRouteBuilder MapSiteEndpoints(this IEndpointRouteBuilder routes)
    {
        var publicGroup = routes.MapGroup("/api/public/sites")
            .WithTags("Sites - Public")
            .AllowAnonymous();

        publicGroup.MapGet("/", GetAllPublicSites)
            .WithName(nameof(GetAllPublicSites))
            .Produces<IEnumerable<PublicSiteResponse>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithSummary("Get All Sites (Public)")
            .WithDescription("Retrieves all public site records.");
        
        publicGroup.MapGet("/{id:int}", GetPublicSiteById)
            .WithName(nameof(GetPublicSiteById))
            .Produces<PublicSiteResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithSummary("Get Site by ID (Public)")
            .WithDescription("Retrieves a public site record.");
        
        var privateGroup = routes.MapGroup("/api/private/sites")
            .WithTags("Sites - Private")
            .RequireAuthorization();

        privateGroup.MapGet("/", GetAllPrivateSites)
            .WithName(nameof(GetAllPrivateSites))
            .Produces<IEnumerable<PrivateSiteResponse>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithSummary("Get All Sites (Private)")
            .WithDescription("Retrieves all private site records.");
        
        privateGroup.MapGet("/{id:int}", GetPrivateSiteById)
            .WithName(nameof(GetPrivateSiteById))
            .Produces<PrivateSiteResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithSummary("Get Site by ID (private)")
            .WithDescription("Retrieves a private site record.");

        privateGroup.MapPost("/", CreateSite)
            .WithName(nameof(CreateSite))
            .Accepts<CreateSiteRequest>("application/json")
            .Produces<PrivateSiteResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithSummary("Create a new site")
            .WithDescription("Create a new site record.");
        
        privateGroup.MapPut("/{id:int}", UpdateSite)
            .WithName(nameof(UpdateSite))
            .Accepts<UpdateSiteRequest>("application/json")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithSummary("Update an existing site")
            .WithDescription("Update an existing site record.");

        privateGroup.MapDelete("/{id:int}", DeleteSite)
            .WithName(nameof(DeleteSite))
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithSummary("Delete a site")
            .WithDescription("Delete a site record.");

        return routes;
    }

    //Handlers
    private static async Task<Ok<IEnumerable<PublicSiteResponse>>> GetAllPublicSites(
    ISiteService service,
    CancellationToken ct)
    {
        return TypedResults.Ok(await service.GetAllPublicSitesAsync(ct));
    }

    private static async Task<Results<Ok<PublicSiteResponse>, NotFound>> GetPublicSiteById(
        int id,
        ISiteService service,
        CancellationToken ct)
    {
        var site = await service.GetPublicSiteByIdAsync(id, ct);
        if (site is null)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.Ok(site);
    }

    private static async Task<Ok<IEnumerable<PrivateSiteResponse>>> GetAllPrivateSites(
    ISiteService service,
    CancellationToken ct)
    {
        return TypedResults.Ok(await service.GetAllPrivateSitesAsync(ct));
    }

    private static async Task<Results<Ok<PrivateSiteResponse>, NotFound>> GetPrivateSiteById(
        int id,
        ISiteService service,
        CancellationToken ct)
    {
        var site = await service.GetPrivateSiteByIdAsync(id, ct);
        if (site is null)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.Ok(site);
    }

    private static async Task<Results<Created<PrivateSiteResponse>, ValidationProblem>> CreateSite(
        CreateSiteRequest request,
        ISiteService service,
        CancellationToken ct)
    {
        var createdSite = await service.CreateSiteAsync(request, ct);
        return TypedResults.Created($"/api/private/sites/{createdSite.Id}", createdSite);
    }

    private static async Task<Results<NoContent, NotFound, ValidationProblem>> UpdateSite(
        int id,
        UpdateSiteRequest request,
        ISiteService service,
        CancellationToken ct)
    {
        var updated = await service.UpdateSiteAsync(id, request, ct);
        if (!updated)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteSite(
        int id,
        ISiteService service,
        CancellationToken ct)
    {
        var deleted = await service.DeleteSiteAsync(id, ct);
        if (!deleted)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.NoContent();
    }
}
