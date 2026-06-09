using ProLink.Domain.Enums;

namespace ProLink.Application.DTOs.Messaging;

public class ConversationDto
{
    public Guid Id { get; set; }
    public ConversationType Type { get; set; }
    public string? Name { get; set; }
    public string CreatedById { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public MessageDto? LastMessage { get; set; }
    public IEnumerable<ConversationParticipantDto> Participants { get; set; } = Array.Empty<ConversationParticipantDto>();
}

public class ConversationParticipantDto
{
    public string UserId { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? ProfilePhotoUrl { get; set; }
}
