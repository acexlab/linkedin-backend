using ProLink.Domain.Common;
using ProLink.Domain.Enums;

namespace ProLink.Domain.Entities;

public class CommentReaction : BaseEntity
{
    public Guid CommentId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ReactionType ReactionType { get; set; }

    public Comment Comment { get; set; } = null!;
    public User User { get; set; } = null!;
}
