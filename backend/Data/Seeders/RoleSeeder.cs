using Microsoft.EntityFrameworkCore;
using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Data.Seeders;

public static class RoleSeeder
{
    private static readonly string[] Roles =
    [
        "SuperAdmin",
        "Admin",
        "Recruiter",
        "CompanyAdmin",
        "User",
        "Guest"
    ];

    public static async Task SeedAsync(ProLinkDbContext context, CancellationToken cancellationToken = default)
    {
        foreach (var roleName in Roles)
        {
            var exists = await context.Roles.AnyAsync(r => r.Name == roleName, cancellationToken);
            if (exists)
            {
                continue;
            }

            context.Roles.Add(new Role
            {
                Id = Guid.NewGuid().ToString(),
                Name = roleName,
                NormalizedName = roleName.ToUpperInvariant()
            });
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
