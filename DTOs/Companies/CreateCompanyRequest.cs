namespace ProLink.Application.DTOs.Companies;

public class CreateCompanyRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Industry { get; set; }
    public string? Size { get; set; }
    public string? Website { get; set; }
    public string? Description { get; set; }
    public int? Founded { get; set; }
    public string? Headquarters { get; set; }
}
