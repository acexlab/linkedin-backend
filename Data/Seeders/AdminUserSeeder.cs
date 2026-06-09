using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Data.Seeders;

public static class AdminUserSeeder
{
    private const string AdminEmail = "admin@linkedin.com";
    private const string AdminPassword = "Admin@123!";
    private const string SuperAdminRole = "SuperAdmin";

    public static async Task SeedAsync(ProLinkDbContext context, CancellationToken cancellationToken = default)
    {
        var existingAdmin = await context.Users
            .FirstOrDefaultAsync(u => u.Email == AdminEmail, cancellationToken);

        if (existingAdmin is not null)
        {
            if (existingAdmin.PasswordHash == null || !existingAdmin.PasswordHash.StartsWith("$2"))
            {
                existingAdmin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(AdminPassword);
                await context.SaveChangesAsync(cancellationToken);
            }
            return;
        }

        var superAdminRole = await context.Roles
            .FirstOrDefaultAsync(r => r.Name == SuperAdminRole, cancellationToken);

        if (superAdminRole is null)
        {
            throw new InvalidOperationException($"Role '{SuperAdminRole}' must be seeded before creating the admin user.");
        }

        var adminUser = new User
        {
            Id = Guid.NewGuid().ToString(),
            Email = AdminEmail,
            UserName = AdminEmail,
            NormalizedEmail = AdminEmail.ToUpperInvariant(),
            NormalizedUserName = AdminEmail.ToUpperInvariant(),
            EmailVerified = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            SecurityStamp = Guid.NewGuid().ToString(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(AdminPassword)
        };

        context.Users.Add(adminUser);
        context.Set<UserRole>().Add(new UserRole
        {
            UserId = adminUser.Id,
            RoleId = superAdminRole.Id
        });

        context.UserProfiles.Add(new UserProfile
        {
            Id = Guid.NewGuid(),
            UserId = adminUser.Id,
            FirstName = "System",
            LastName = "Administrator",
            Headline = "LinkedIn Super Administrator",
            CreatedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync(cancellationToken);
    }
}
