using AeonRegistry.AeonRegistryAPI.Endpoints.Home.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AeonRegistry.AeonRegistryAPI.Endpoints.Home;

public static class HomeEndpoints
{
    public static IEndpointRouteBuilder MapHomeEndpoints(this IEndpointRouteBuilder route)
    {
        var homeGroup = route.MapGroup("/api/home")
            .WithTags("Home");

        homeGroup.MapGet("/welcome", GetWelcomeMessage)
            .WithName("GetWelcomeMessage")
            .WithSummary("Welcome Message")
            .WithDescription("Displays a welcome message");

        return route;
    }

    private static Ok<WelcomeResponse> GetWelcomeMessage(CancellationToken cancellationToken)
    {
        var response = new WelcomeResponse
            {
                Message = "Welcome to AeonRegistry API",
                Version = "1.0.0",
                TimeOnly = DateTime.Now.ToString("T"),
                Location = "Extension Method"
            };

        return TypedResults.Ok(response);
    }
}
