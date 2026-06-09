namespace ProLink.Application.DTOs.User;

public class UpdateProfileRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Headline { get; set; }
    public string? Bio { get; set; }
    public string? Location { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public string? CoverPhotoUrl { get; set; }
    public bool? OpenToWork { get; set; }
    public bool? IsHiring { get; set; }
    public bool? AutoApplyEnabled { get; set; }
    public string? AutoApplyKeyword { get; set; }
    public string? AutoApplyLocation { get; set; }
    public string? AutoApplyJobType { get; set; }
}
