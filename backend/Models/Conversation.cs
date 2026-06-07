using ProLink.Domain.Common;
using ProLink.Domain.Enums;

namespace ProLink.Domain.Entities;

public class Conversation : BaseEntity
{
    public ConversationType Type { get; set; }
    public string? Name { get; set; }
    public string CreatedById { get; set; } = string.Empty;

    public User CreatedBy { get; set; } = null!;
    public ICollection<ConversationParticipant> Participants { get; set; } = new List<ConversationParticipant>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
