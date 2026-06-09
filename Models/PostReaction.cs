using ProLink.Domain.Common;
using ProLink.Domain.Enums;

namespace ProLink.Domain.Entities;

public class PostReaction : BaseEntity
{
    public Guid PostId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ReactionType ReactionType { get; set; }

    public Post Post { get; set; } = null!;
    public User User { get; set; } = null!;
}
