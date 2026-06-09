using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class SavedJob : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public Guid JobId { get; set; }
    public DateTime SavedAt { get; set; }

    public User User { get; set; } = null!;
    public JobListing Job { get; set; } = null!;
}
