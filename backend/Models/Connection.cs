using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class Connection : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string ConnectedUserId { get; set; } = string.Empty;
    public DateTime ConnectedAt { get; set; }

    public User User { get; set; } = null!;
    public User ConnectedUser { get; set; } = null!;
}
