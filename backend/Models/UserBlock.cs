using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class UserBlock : BaseEntity
{
    public string BlockerId { get; set; } = string.Empty;
    public string BlockedId { get; set; } = string.Empty;
    public DateTime BlockedAt { get; set; }

    public User Blocker { get; set; } = null!;
    public User Blocked { get; set; } = null!;
}
