namespace ProLink.Application.DTOs.Messaging;

public class MessageDto
{
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public string? SenderName { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public bool DeletedForAll { get; set; }
    public bool IsRead { get; set; }
}
