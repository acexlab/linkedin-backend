using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class PollOption : BaseEntity
{
    public Guid PollId { get; set; }
    public string OptionText { get; set; } = string.Empty;

    public Poll Poll { get; set; } = null!;
    public ICollection<PollVote> Votes { get; set; } = new List<PollVote>();
}
