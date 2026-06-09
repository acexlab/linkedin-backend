using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class ProfileView : BaseEntity
{
    public string ProfileUserId { get; set; } = string.Empty;
    public string ViewerUserId { get; set; } = string.Empty;
    public DateTime ViewedAt { get; set; }

    public User ProfileUser { get; set; } = null!;
    public User ViewerUser { get; set; } = null!;
}
