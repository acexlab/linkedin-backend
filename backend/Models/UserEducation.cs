using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class UserEducation : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string School { get; set; } = string.Empty;
    public string? Degree { get; set; }
    public string? FieldOfStudy { get; set; }
    public int? StartYear { get; set; }
    public int? EndYear { get; set; }

    public User User { get; set; } = null!;
}
