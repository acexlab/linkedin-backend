using ProLink.Application.DTOs.Admin;
using ProLink.Application.DTOs.Common;

namespace ProLink.Application.Services.Interfaces;

public interface IAdminService
{
    Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<PaginatedResponse<UserManagementDto>> GetUsersAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task SuspendUserAsync(string adminId, string userId, CancellationToken cancellationToken = default);
    Task ActivateUserAsync(string adminId, string userId, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<ReportDto>> GetReportsAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ReportDto> UpdateReportStatusAsync(string adminId, Guid reportId, UpdateReportStatusRequest request, CancellationToken cancellationToken = default);
    Task<AnalyticsDto> GetAnalyticsAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
