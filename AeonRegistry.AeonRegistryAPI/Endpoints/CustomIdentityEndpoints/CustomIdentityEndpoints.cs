using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using AeonRegistry.AeonRegistryAPI.Endpoints.CustomIdentityEndpoints.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore.Update;

namespace AeonRegistry.AeonRegistryAPI.Endpoints.CustomIdentityEndpoints;

public static class CustomIdentityEndpoints
{
    public static IEndpointRouteBuilder MapCustomIdentityEntpoints(this IEndpointRouteBuilder route)
    {
        var group = route.MapGroup("/api/auth")
            .WithTags("Admin");

        group.MapPost("/register-admin", RegisterUser)
            .WithName("RegisterAdmin")
            .WithSummary("Register a User")
            .WithDescription("Registers a user must have admin role")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);
        //.RequireAuthorization("AdminPolicy");

        group.MapPost("/reset-password", ResetPassword)
            .WithName("ResetPassword")
            .WithDescription("Custom reset password for a user")
            .WithSummary("Custom Reset Password")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapPost("/forgot-password", ForgotPassword)
            .WithName("ForgotPassword")
            .WithDescription("Custom forgot password flow")
            .WithSummary("Custom Forgot Password")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("/manage/profile", GetProfileInfo)
            .WithName("GetProfileInfo")
            .WithDescription("Get current user profile info")
            .WithSummary("Get the current user profile")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound)
            .RequireAuthorization();

        group.MapPut("/manage/profile", UpdateProfile)
            .WithName("UpdateProfile")
            .WithDescription("Update current user profile info")
            .WithSummary("Update the current user profile")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound)
            .RequireAuthorization();
        
        group.MapGet("/manage/users", ListAllUsers)
            .WithName("ListAllUsers")
            .WithDescription("Retrieve the list of users")
            .WithSummary("Retrieve the list of all users registered")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound)
            .Produces<IEnumerable<UserProfileResponse>>()
            .RequireAuthorization();

        return route;
    }

    private static async Task<IResult> RegisterUser(
        RegisterUserRequest request,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IEmailSender emailSender,
        IConfiguration config
    )
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return Results.BadRequest(new { Error = "Email is required." });
        }

        if (await userManager.FindByEmailAsync(request.Email) is not null)
        {
            return Results.BadRequest(new { Error = $"User with email {request.Email} already exists." });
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
            return Results.BadRequest(new { Error = created.Errors });
        }

        if (await roleManager.RoleExistsAsync("Researcher"))
        {
            await userManager.AddToRoleAsync(user, "Researcher");
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        var baseUrl = config["BaseUrl"] ?? "https://localhost:7114";
        var setpasswordLink = $"{baseUrl}/setpassword.html?email={request.Email}&resetCode={encodedToken}";

        await emailSender.SendEmailAsync(
            request.Email,
            "Password change",
            $"""
            Your account has been created, please follow the link bellow to change your password.

            {setpasswordLink}

            """
        );

        return Results.Ok(new { Message = $"User {user.Email} created. Password reset link send." });
    }

    private static async Task<IResult> ResetPassword(
        ResetPasswordRequest request,
        UserManager<ApplicationUser> userManager
    )
    {
        if (string.IsNullOrEmpty(request.Email) ||
            string.IsNullOrEmpty(request.ResetCode) ||
            string.IsNullOrEmpty(request.NewPassword))
        {
            return Results.BadRequest(new { Message = "All fields are required" });
        }

        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is null)
        {
            return Results.BadRequest(new { Message = "User not found." });
        }

        try
        {
            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.ResetCode));

            var result = await userManager.ResetPasswordAsync(user, decodedToken, request.NewPassword);

            if (result.Succeeded)
            {
                return Results.Ok(new { Message = "Password reset successful." });
            }

            return Results.BadRequest(new { Message = "Error" });
        }
        catch (FormatException)
        {
            return Results.BadRequest(new { Message = "Invalid Token" });
        }
        catch (Exception)
        {
            return Results.InternalServerError(new { Message = "Oups, something went wrong." });
        }
    }

    private static async Task<IResult> ForgotPassword(
        ForgotPasswordRequest request,
        UserManager<ApplicationUser> userManager,
        IEmailSender emailSender,
        IConfiguration config
    )
    {
        if (string.IsNullOrEmpty(request.Email))
        {
            return Results.BadRequest(new { Message = "Email is required." });
        }

        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is null)
        {
            return Results.Ok(new { Message = "If the user exists, we'll send a password reset link." });
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        var baseUrl = config["BaseUrl"] ?? "https://localhost:7114";
        var resetLink = $"{baseUrl}/reset-password.html?email={request.Email}&resetCode={encodedToken}";

        await emailSender.SendEmailAsync(
            request.Email,
            "Password reset",
            $"""
            To reset your password, please follow the link bellow.

            {resetLink}

            """
        );

        return Results.Ok(new { Message = "If the user exists, we'll send a password reset link." });
    }

    private static async Task<IResult> GetProfileInfo(
        ClaimsPrincipal principal,
        UserManager<ApplicationUser> userManager
    )
    {
        var user = await userManager.GetUserAsync(principal);

        if (user is null)
        {
            return Results.NotFound();
        }

        var response = new UserProfileResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName
        };

        return Results.Ok(response);
    }

    private static async Task<IResult> UpdateProfile(
        UpdateUserProfileRequest request,
        ClaimsPrincipal principal,
        UserManager<ApplicationUser> userManager
    )
    {
        if (string.IsNullOrEmpty(request.FirstName) ||
            string.IsNullOrEmpty(request.LastName))
        {
            return Results.BadRequest(new {Message = "Firstname and Lastname must be filled."});
        }

        var user = await userManager.GetUserAsync(principal);

        if (user is null)
        {
            return Results.NotFound();
        }

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;

        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            return Results.BadRequest(new {Message = $"Update failed : {result.Errors}"});
        }

        return Results.Ok(new {Message = "Profile updated successfuly"});
    }

    private static async Task<IResult> ListAllUsers(
        UserManager<ApplicationUser> userManager
    )
    {
        var users = userManager.Users
            .Select(u => new UserProfileResponse
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.FirstName,
                FullName = u.FullName
            }).ToList();
            
        return Results.Ok(users);
    }
}
