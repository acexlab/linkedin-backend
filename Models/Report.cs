using ProLink.Domain.Common;
using ProLink.Domain.Enums;

namespace ProLink.Domain.Entities;

public class Report : BaseEntity
{
    public string ReportedByUserId { get; set; } = string.Empty;
    public ReportEntityType EntityType { get; set; }
    public Guid EntityId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public ReportStatus Status { get; set; }
    public string? AssignedToAdminId { get; set; }
    public DateTime? ResolvedAt { get; set; }

    public User ReportedByUser { get; set; } = null!;
    public User? AssignedToAdmin { get; set; }
}
