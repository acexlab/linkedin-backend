using ProLink.Domain.Enums;

namespace ProLink.Application.DTOs.Admin;

public class ReportDto
{
    public Guid Id { get; set; }
    public string ReportedByUserId { get; set; } = string.Empty;
    public ReportEntityType EntityType { get; set; }
    public Guid EntityId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public ReportStatus Status { get; set; }
    public string? AssignedToAdminId { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateReportStatusRequest
{
    public ReportStatus Status { get; set; }
}
