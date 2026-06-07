namespace ProLink.Application.DTOs.Companies;

public class CompanyDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? BannerUrl { get; set; }
    public string? Industry { get; set; }
    public string? Size { get; set; }
    public string? Website { get; set; }
    public string? Description { get; set; }
    public int? Founded { get; set; }
    public string? Headquarters { get; set; }
    public string CreatedById { get; set; } = string.Empty;
    public bool IsVerified { get; set; }
    public int FollowerCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
