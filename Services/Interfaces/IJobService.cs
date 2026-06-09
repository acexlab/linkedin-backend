using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Jobs;

namespace ProLink.Application.Services.Interfaces;

public interface IJobService
{
    Task<PaginatedResponse<JobListingDto>> SearchJobsAsync(string? query, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<JobListingDto> GetJobAsync(Guid jobId, CancellationToken cancellationToken = default);
    Task<JobListingDto> CreateJobAsync(string userId, CreateJobRequest request, CancellationToken cancellationToken = default);
    Task<ApplicationDto> ApplyAsync(string userId, Guid jobId, ApplyJobRequest request, CancellationToken cancellationToken = default);
    Task<ApplicationDto> UpdateApplicationStatusAsync(string userId, Guid applicationId, UpdateApplicationStatusRequest request, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<ApplicationDto>> GetApplicationsForJobAsync(string userId, Guid jobId, int page, int pageSize, CancellationToken cancellationToken = default);
}
