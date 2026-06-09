using ProLink.Domain.Common;
using ProLink.Domain.Enums;

namespace ProLink.Domain.Entities;

public class Notification : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string? SourceUserId { get; set; }
    public Guid? SourceEntityId { get; set; }
    public string? SourceEntityType { get; set; }
    public bool IsRead { get; set; }

    public User User { get; set; } = null!;
    public User? SourceUser { get; set; }
}
