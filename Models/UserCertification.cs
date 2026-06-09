using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class UserCertification : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Issuer { get; set; }
    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? CredentialUrl { get; set; }

    public User User { get; set; } = null!;
}
