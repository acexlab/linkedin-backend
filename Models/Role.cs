using Microsoft.AspNetCore.Identity;

namespace ProLink.Domain.Entities;

public class Role : IdentityRole
{
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
