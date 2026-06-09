using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class UserSkill : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string SkillName { get; set; } = string.Empty;
    public int OrderIndex { get; set; }

    public User User { get; set; } = null!;
    public ICollection<SkillEndorsement> Endorsements { get; set; } = new List<SkillEndorsement>();
}
