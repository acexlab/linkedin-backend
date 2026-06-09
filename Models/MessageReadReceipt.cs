using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class MessageReadReceipt : BaseEntity
{
    public Guid MessageId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime ReadAt { get; set; }

    public Message Message { get; set; } = null!;
    public User User { get; set; } = null!;
}
