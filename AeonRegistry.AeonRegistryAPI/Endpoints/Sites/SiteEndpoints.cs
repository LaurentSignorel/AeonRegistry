using System;
using AeonRegistry.AeonRegistryAPI.Models.Response;
using AeonRegistry.AeonRegistryAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AeonRegistry.AeonRegistryAPI.Endpoints.Sites;

public static class SiteEndpoints
{
    //Enpoints groups
    public static IEndpointRouteBuilder MapSiteEndpoints(this IEndpointRouteBuilder routes)
    {
        var publicGroup = routes.MapGroup("/api/sites")
            .WithTags("Sites - Public");

        publicGroup.MapGet("/", GetAllPublicSites)
            .WithName(nameof(GetAllPublicSites))
            .Produces<IEnumerable<PublicSiteResponse>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithSummary("Get All Sites (Public)")
            .WithDescription("Retrieves all public site records.")
            .AllowAnonymous();
        
        publicGroup.MapGet("/{id:int}", GetPublicSiteById)
            .WithName(nameof(GetPublicSiteById))
            .Produces<PublicSiteResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError)
            .WithSummary("Get Site by ID (Public)")
            .WithDescription("Retrieves a public site record.")
            .AllowAnonymous();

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
}
