using ProLink.Domain.Enums;

namespace ProLink.Application.DTOs.Messaging;

public class CreateConversationRequest
{
    public ConversationType Type { get; set; }
    public string? Name { get; set; }
    public IEnumerable<string> ParticipantIds { get; set; } = Array.Empty<string>();
}
