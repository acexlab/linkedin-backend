namespace ProLink.Application.DTOs.User;

public class SkillDto
{
    public Guid Id { get; set; }
    public string SkillName { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
    public int EndorsementCount { get; set; }
}

public class AddSkillRequest
{
    public string SkillName { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
}
