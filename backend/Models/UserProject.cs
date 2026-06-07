using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class UserProject : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? ProjectUrl { get; set; }

    public User User { get; set; } = null!;
}
