using ProLink.Domain.Common;
using ProLink.Domain.Enums;

namespace ProLink.Domain.Entities;

public class MessageReaction : BaseEntity
{
    public Guid MessageId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ReactionType ReactionType { get; set; }

    public Message Message { get; set; } = null!;
    public User User { get; set; } = null!;
}
