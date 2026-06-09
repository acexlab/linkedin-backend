using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class SavedPost : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public Guid PostId { get; set; }
    public DateTime SavedAt { get; set; }

    public User User { get; set; } = null!;
    public Post Post { get; set; } = null!;
}
