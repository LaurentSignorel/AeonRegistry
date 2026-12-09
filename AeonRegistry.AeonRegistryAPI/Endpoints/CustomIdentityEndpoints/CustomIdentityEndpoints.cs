using System.Text;
using AeonRegistry.AeonRegistryAPI.Endpoints.CustomIdentityEndpoints.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.WebUtilities;

namespace AeonRegistry.AeonRegistryAPI.Endpoints.CustomIdentityEndpoints;

public static class CustomIdentityEndpoints
{
    public static IEndpointRouteBuilder MapCustomIdentityEntpoints(this IEndpointRouteBuilder route)
    {
        //step 1 make a group
        var group = route.MapGroup("/api/auth")
            .WithTags("Admin");

        //step 2 make endpoints in the group
        group.MapPost("/register-admin", RegisterUser)
            .WithName("RegisterAdmin")
            .WithSummary("Register a User")
            .WithDescription("Registers a user must have admin role");
            //.RequireAuthorization("AdminPolicy");

        //step 3 implement route handlers


        //step 4 return the route
        return route;
    }

    private static async Task<IResult> RegisterUser(
        RegisterUserRequest request,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IEmailSender emailSender,
        IConfiguration config)
    {
        if(await userManager.FindByEmailAsync(request.Email) is not null)
        {
            return Results.BadRequest(new {Error = $"User with email {request.Email} already exists."});
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var tempPassword = "TempPassord123!";

        var created = await userManager.CreateAsync(user, tempPassword);

        if (!created.Succeeded)
        {
            return Results.BadRequest(new {Error = created.Errors});
        }

        if(await roleManager.RoleExistsAsync("Researcher"))
        {
            await userManager.AddToRoleAsync(user, "Researcher");
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        var baseUrl = config["BaseUrl"] ?? "https://localhost:7114";

        await emailSender.SendEmailAsync(
            request.Email,
            "Password change",
            $"""
            Your account has been created, please follow the link bellow to change your password.

            {baseUrl}/setpassword.html?email={request.Email}&resetCode={encodedToken}

            """
        );

        return Results.Ok(new {Message = $"User {user.Email} created. Password reset link send."});
    }
}
