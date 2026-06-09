using ProLink.Domain.Enums;

namespace ProLink.Application.DTOs.Feed;

public class ReactionDto
{
    public Guid Id { get; set; }
    public Guid PostId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ReactionType ReactionType { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AddReactionRequest
{
    public ReactionType ReactionType { get; set; }
}
