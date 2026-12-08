using Microsoft.OpenApi;

namespace AeonRegistry.AeonRegistryAPI.Extensions;

public static class OpenAPISwaggerExtensions
{
    public static IServiceCollection AddOpenAPISwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(config =>
        {
            config.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "AeonRegistry API",
                Version = "v1",
                Description = """

                <img src="/images/AeonRegistryLogoBLK.png" height="120" alt="AeonRegistry Logo" />

                ## Welcome to the AeonRegistry API documentation!

                Internal API for managing recovered artifacts and reserch data.
                Provides secure access for field researchers and analysts.

                ### Key Features:
                - Site and Artifact catalog
                - Research records submissions
                - Secure media storage
                - User role management

                """,
                Contact = new OpenApiContact
                {
                    Name = "AeonRegistry Support",
                    Email = "laurent.signorel@outlook.com"
                }
            });

            config.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter 'Bearer' [space] and then your valid JWT token"
            });

            config.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecuritySchemeReference("Bearer", document),
                    []
                }
            });
        });

        return services;
    }
}
