using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ProLink.Application.Common.Exceptions;
using ProLink.Application.DTOs.Admin;
using ProLink.Application.DTOs.Common;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Enums;

namespace ProLink.Application.Services;

public class AdminService : IAdminService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AdminService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var users = _unitOfWork.Users.Query();
        return new AdminDashboardDto
        {
            TotalUsers = await users.CountAsync(cancellationToken),
            ActiveUsers = await users.CountAsync(u => u.IsActive && !u.IsSuspended, cancellationToken),
            SuspendedUsers = await users.CountAsync(u => u.IsSuspended, cancellationToken),
            TotalPosts = await _unitOfWork.Posts.Query().CountAsync(cancellationToken),
            PendingReports = await _unitOfWork.Reports.Query()
                .CountAsync(r => r.Status == ReportStatus.Pending, cancellationToken),
            TotalCompanies = await _unitOfWork.Companies.Query().CountAsync(cancellationToken),
            OpenJobs = await _unitOfWork.JobListings.Query().CountAsync(j => j.IsActive, cancellationToken)
        };
    }

    public async Task<PaginatedResponse<UserManagementDto>> GetUsersAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default)
    {
        var users = _unitOfWork.Users.Query();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim().ToLowerInvariant();
            users = users.Where(u =>
                u.Email.ToLower().Contains(q) ||
                u.UserName.ToLower().Contains(q));
        }

        users = users.OrderByDescending(u => u.CreatedAt);
        var total = await users.CountAsync(cancellationToken);
        var pageUsers = await users.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        var items = new List<UserManagementDto>();

        foreach (var user in pageUsers)
        {
            var dto = _mapper.Map<UserManagementDto>(user);
            var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == user.Id, cancellationToken);
            var profile = profiles.FirstOrDefault();
            if (profile is not null)
                dto.FullName = $"{profile.FirstName} {profile.LastName}".Trim();

            var userRoles = await _unitOfWork.UserRoles.ListAsync(ur => ur.UserId == user.Id, cancellationToken);
            if (userRoles.Count > 0)
            {
                var roleIds = userRoles.Select(ur => ur.RoleId).ToHashSet();
                var roles = await _unitOfWork.Roles.ListAsync(r => roleIds.Contains(r.Id), cancellationToken);
                dto.Roles = roles.Select(r => r.Name);
            }

            items.Add(dto);
        }

        return new PaginatedResponse<UserManagementDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task SuspendUserAsync(string adminId, string userId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("User not found.");
        user.IsSuspended = true;
        user.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ActivateUserAsync(string adminId, string userId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("User not found.");
        user.IsSuspended = false;
        user.IsActive = true;
        user.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PaginatedResponse<ReportDto>> GetReportsAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Reports.Query().OrderByDescending(r => r.CreatedAt);
        var total = await query.CountAsync(cancellationToken);
        var reports = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return new PaginatedResponse<ReportDto>
        {
            Items = _mapper.Map<List<ReportDto>>(reports),
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<ReportDto> UpdateReportStatusAsync(string adminId, Guid reportId, UpdateReportStatusRequest request, CancellationToken cancellationToken = default)
    {
        var report = await _unitOfWork.Reports.GetByIdAsync(reportId, cancellationToken)
            ?? throw new NotFoundException("Report not found.");

        report.Status = request.Status;
        report.AssignedToAdminId = adminId;
        if (request.Status is ReportStatus.Resolved or ReportStatus.Dismissed)
            report.ResolvedAt = DateTime.UtcNow;
        report.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Reports.Update(report);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<ReportDto>(report);
    }

    public async Task<AnalyticsDto> GetAnalyticsAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        var users = await _unitOfWork.Users.Query()
            .Where(u => u.CreatedAt >= from && u.CreatedAt <= to)
            .ToListAsync(cancellationToken);

        return new AnalyticsDto
        {
            From = from,
            To = to,
            NewUsers = users.Count,
            NewPosts = await _unitOfWork.Posts.Query()
                .CountAsync(p => p.CreatedAt >= from && p.CreatedAt <= to, cancellationToken),
            NewConnections = await _unitOfWork.Connections.Query()
                .CountAsync(c => c.ConnectedAt >= from && c.ConnectedAt <= to, cancellationToken),
            NewJobApplications = await _unitOfWork.JobApplications.Query()
                .CountAsync(a => a.AppliedAt >= from && a.AppliedAt <= to, cancellationToken),
            UsersByDay = users
                .GroupBy(u => u.CreatedAt.Date)
                .ToDictionary(g => g.Key.ToString("yyyy-MM-dd"), g => g.Count())
        };
    }
}
