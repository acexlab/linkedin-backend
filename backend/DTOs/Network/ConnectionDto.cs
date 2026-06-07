namespace ProLink.Application.DTOs.Network;

public class ConnectionDto
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string ConnectedUserId { get; set; } = string.Empty;
    public string? ConnectedUserName { get; set; }
    public string? ConnectedUserPhotoUrl { get; set; }
    public DateTime ConnectedAt { get; set; }
}
