using ProLink.Domain.Enums;

namespace ProLink.Application.DTOs.Network;

public class ConnectionRequestDto
{
    public Guid Id { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public string ReceiverId { get; set; } = string.Empty;
    public string? SenderName { get; set; }
    public string? ReceiverName { get; set; }
    public ConnectionStatus Status { get; set; }
    public DateTime SentAt { get; set; }
    public string? Message { get; set; }
}

public class SendConnectionRequestDto
{
    public string ReceiverId { get; set; } = string.Empty;
    public string? Message { get; set; }
}
