using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class Poll : BaseEntity
{
    public Guid PostId { get; set; }
    public string Question { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }

    public Post Post { get; set; } = null!;
    public ICollection<PollOption> Options { get; set; } = new List<PollOption>();
    public ICollection<PollVote> Votes { get; set; } = new List<PollVote>();
}
