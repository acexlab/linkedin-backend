using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class PollVote : BaseEntity
{
    public Guid PollId { get; set; }
    public Guid PollOptionId { get; set; }
    public string UserId { get; set; } = string.Empty;

    public Poll Poll { get; set; } = null!;
    public PollOption PollOption { get; set; } = null!;
    public User User { get; set; } = null!;
}
