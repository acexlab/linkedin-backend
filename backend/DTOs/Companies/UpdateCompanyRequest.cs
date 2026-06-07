namespace ProLink.Application.DTOs.Companies;

public class UpdateCompanyRequest
{
    public string? Name { get; set; }
    public string? LogoUrl { get; set; }
    public string? BannerUrl { get; set; }
    public string? Industry { get; set; }
    public string? Size { get; set; }
    public string? Website { get; set; }
    public string? Description { get; set; }
    public int? Founded { get; set; }
    public string? Headquarters { get; set; }
}
