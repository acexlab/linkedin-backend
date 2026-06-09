using ProLink.Domain.Common;
using ProLink.Domain.Enums;

namespace ProLink.Domain.Entities;

public class UserLanguage : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public ProficiencyLevel Proficiency { get; set; }

    public User User { get; set; } = null!;
}
