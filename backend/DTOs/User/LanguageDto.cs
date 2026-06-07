using ProLink.Domain.Enums;

namespace ProLink.Application.DTOs.User;

public class LanguageDto
{
    public Guid Id { get; set; }
    public string Language { get; set; } = string.Empty;
    public ProficiencyLevel Proficiency { get; set; }
}

public class AddLanguageRequest
{
    public string Language { get; set; } = string.Empty;
    public ProficiencyLevel Proficiency { get; set; }
}
