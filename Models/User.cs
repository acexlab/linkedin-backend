using System;
using Microsoft.AspNetCore.Identity;

namespace ProLink.Domain.Entities;

public class User : IdentityUser
{
    public bool EmailVerified
    {
        get => EmailConfirmed;
        set => EmailConfirmed = value;
    }

    public string? TwoFactorSecret { get; set; }
    public string? OtpCode { get; set; }
    public DateTime? OtpExpiry { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsSuspended { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public UserProfile? UserProfile { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
