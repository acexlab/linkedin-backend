namespace ProLink.Application.DTOs.User;

public class EducationDto
{
    public Guid Id { get; set; }
    public string School { get; set; } = string.Empty;
    public string? Degree { get; set; }
    public string? FieldOfStudy { get; set; }
    public int? StartYear { get; set; }
    public int? EndYear { get; set; }
}

public class AddEducationRequest
{
    public string School { get; set; } = string.Empty;
    public string? Degree { get; set; }
    public string? FieldOfStudy { get; set; }
    public int? StartYear { get; set; }
    public int? EndYear { get; set; }
}
