namespace AeonRegistry.AeonRegistryAPI.Extensions;

public static class OpenAPISwaggerExtensions
{
    public static IServiceCollection AddOpenAPISwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services;
    }
}
