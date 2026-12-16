using System;

namespace AeonRegistry.AeonRegistryAPI.Filters;

public class ExceptionHandlingFilter(
    ILogger<ExceptionHandlingFilter> logger
) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        try
        {
            return await next(context);
        }
        catch (Exception ex)
        {
            var env = context.HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
            var isDev = env.IsDevelopment();
            var message = isDev ? ex.ToString() : "Contact admin site.";
            
            logger.LogInformation("Internal ERROR Handler!");
            logger.LogError(ex, null);

            return Results.Problem(
                detail: message,
                statusCode: StatusCodes.Status500InternalServerError,
                title: "An unexpected error occurred.");
        }
    }
}
