using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class Company : BaseEntity
{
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

    public User CreatedBy { get; set; } = null!;
    public ICollection<CompanyAdmin> Admins { get; set; } = new List<CompanyAdmin>();
    public ICollection<CompanyFollower> Followers { get; set; } = new List<CompanyFollower>();
    public ICollection<JobListing> JobListings { get; set; } = new List<JobListing>();
    public ICollection<Post> Posts { get; set; } = new List<Post>();
}
