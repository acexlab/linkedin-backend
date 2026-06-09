using ProLink.Domain.Common;
using ProLink.Domain.Enums;

namespace ProLink.Domain.Entities;

public class CompanyAdmin : BaseEntity
{
    public Guid CompanyId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public CompanyAdminRole Role { get; set; }

    public Company Company { get; set; } = null!;
    public User User { get; set; } = null!;
}
