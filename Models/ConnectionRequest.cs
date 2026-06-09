using ProLink.Domain.Common;
using ProLink.Domain.Enums;

namespace ProLink.Domain.Entities;

public class ConnectionRequest : BaseEntity
{
    public string SenderId { get; set; } = string.Empty;
    public string ReceiverId { get; set; } = string.Empty;
    public ConnectionStatus Status { get; set; }
    public DateTime SentAt { get; set; }
    public DateTime? RespondedAt { get; set; }
    public string? Message { get; set; }

    public User Sender { get; set; } = null!;
    public User Receiver { get; set; } = null!;
}
