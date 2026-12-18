using AeonRegistry.AeonRegistryAPI.Endpoints.Artifacts;
using AeonRegistry.AeonRegistryAPI.Endpoints.CustomIdentityEndpoints;
using AeonRegistry.AeonRegistryAPI.Endpoints.Home;
using AeonRegistry.AeonRegistryAPI.Endpoints.Sites;
using AeonRegistry.AeonRegistryAPI.Services;
using AeonRegistry.AeonRegistryAPI.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddOpenAPISwagger();

var connectionString = DataUtility.GetConnectionString(builder.Configuration);
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
   options.UseNpgsql(connectionString);
});

builder.Services.AddIdentityApiEndpoints<ApplicationUser>(options =>
{
   options.SignIn.RequireConfirmedAccount = false;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));

builder.Services.AddTransient<IEmailSender, ConsoleEmailService>();
builder.Services.AddScoped<ISiteService, SiteService>();
builder.Services.AddScoped<IArtifactMediaFileService, ArtifactMediaFileService>();
builder.Services.AddScoped<IArtifactService, ArtifactService>();

builder.Services.AddValidation();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    await DataSeed.ManageDataAsync(scope.ServiceProvider);
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<BlockIdentityEndpoints>();

var authGroupRoute = app.MapGroup("/api/auth")
    .WithTags("Admin");
authGroupRoute.MapIdentityApi<ApplicationUser>();

app.MapCustomIdentityEntpoints();
app.MapSiteEndpoints();
app.MapArtifactEndpoints();
app.MapArtifactMediaFileEndpoints();

app.MapHomeEndpoints();

app.Run();

