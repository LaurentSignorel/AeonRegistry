using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace AeonRegistry.AeonRegistryAPI.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    
}
