namespace ProLink.Application.DTOs.Network;

public class SuggestionDto
{
    public string UserId { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? Headline { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public int MutualConnections { get; set; }
}
