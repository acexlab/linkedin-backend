namespace ProLink.Application.DTOs.Network;

public class FollowDto
{
    public Guid Id { get; set; }
    public string FollowerId { get; set; } = string.Empty;
    public string FollowingId { get; set; } = string.Empty;
    public string? FollowingName { get; set; }
    public DateTime FollowedAt { get; set; }
}
