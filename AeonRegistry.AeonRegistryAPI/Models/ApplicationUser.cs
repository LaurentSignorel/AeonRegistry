using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AeonRegistry.AeonRegistryAPI.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    public string? FirstName {get; set;}
    [Required]
    public string? LastName {get; set;}
    public string FullName => $"{FirstName} {LastName}";
}
