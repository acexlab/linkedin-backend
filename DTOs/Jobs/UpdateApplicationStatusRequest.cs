using ProLink.Domain.Enums;

namespace ProLink.Application.DTOs.Jobs;

public class UpdateApplicationStatusRequest
{
    public ApplicationStatus Status { get; set; }
}
