using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class SkillEndorsement : BaseEntity
{
    public Guid UserSkillId { get; set; }
    public string EndorsedByUserId { get; set; } = string.Empty;

    public UserSkill UserSkill { get; set; } = null!;
    public User EndorsedByUser { get; set; } = null!;
}
