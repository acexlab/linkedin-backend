using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProLink.Application.DTOs.Admin;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Jobs;
using ProLink.Application.DTOs.Companies;
using ProLink.Application.Services.Interfaces;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Common.Exceptions;
using System.Security.Claims;

namespace ProLink.API.Controllers;

[Authorize(Roles = "SuperAdmin,Admin")]
[Route("api/admin")]
[ApiController]
public class AdminController : ApiControllerBase
{
    private readonly IAdminService _adminService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AdminController(IAdminService adminService, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _adminService = adminService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<ApiResponse<AdminDashboardDto>>> GetDashboard(CancellationToken cancellationToken)
    {
        var result = await _adminService.GetDashboardAsync(cancellationToken);
        return OkResponse(result, "Dashboard summary loaded.");
    }

    [HttpGet("users")]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<UserManagementDto>>>> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetUsersAsync(page, pageSize, search, cancellationToken);
        return OkResponse(result, "Users list retrieved.");
    }

    [HttpPut("users/{id}")]
    public async Task<ActionResult<ApiResponse<UserManagementDto>>> UpdateUser(string id, [FromBody] AdminUpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        user.Email = request.Email;
        user.UserName = request.UserName;
        user.IsActive = request.IsActive;
        user.IsSuspended = request.IsSuspended;
        user.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Users.Update(user);

        var profile = (await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == id, cancellationToken)).FirstOrDefault();
        if (profile != null && request.Profile != null)
        {
            profile.FirstName = request.Profile.FirstName ?? profile.FirstName;
            profile.LastName = request.Profile.LastName ?? profile.LastName;
            profile.Headline = request.Profile.Headline ?? profile.Headline;
            _unitOfWork.UserProfiles.Update(profile);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<UserManagementDto>(user);
        if (profile != null)
        {
            dto.FullName = $"{profile.FirstName} {profile.LastName}".Trim();
        }
        return Ok(ApiResponse<UserManagementDto>.Ok(dto, "User updated successfully."));
    }

    [HttpDelete("users/{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteUser(string id, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        _unitOfWork.Users.Remove(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(null, "User deleted successfully."));
    }

    [HttpPost("users/{userId}/suspend")]
    public async Task<ActionResult<ApiResponse<object>>> SuspendUser(string userId, CancellationToken cancellationToken)
    {
        await _adminService.SuspendUserAsync(UserId, userId, cancellationToken);
        return OkResponse<object>(null, "User suspended successfully.");
    }

    [HttpPost("users/{userId}/activate")]
    public async Task<ActionResult<ApiResponse<object>>> ActivateUser(string userId, CancellationToken cancellationToken)
    {
        await _adminService.ActivateUserAsync(UserId, userId, cancellationToken);
        return OkResponse<object>(null, "User activated successfully.");
    }

    [HttpGet("reports")]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<ReportDto>>>> GetReports([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetReportsAsync(page, pageSize, cancellationToken);
        return OkResponse(result, "Reports retrieved.");
    }

    [HttpPut("reports/{reportId}/status")]
    public async Task<ActionResult<ApiResponse<ReportDto>>> UpdateReportStatus(Guid reportId, [FromBody] UpdateReportStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _adminService.UpdateReportStatusAsync(UserId, reportId, request, cancellationToken);
        return OkResponse(result, "Report status updated.");
    }

    [HttpGet("analytics")]
    public async Task<ActionResult<ApiResponse<AnalyticsDto>>> GetAnalytics([FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken cancellationToken)
    {
        var result = await _adminService.GetAnalyticsAsync(from, to, cancellationToken);
        return OkResponse(result, "Analytics loaded.");
    }

    [HttpGet("jobs")]
    public async Task<ActionResult<ApiResponse<IEnumerable<JobListingDto>>>> GetJobs(CancellationToken cancellationToken)
    {
        var jobs = await _unitOfWork.JobListings.ListAsync(cancellationToken: cancellationToken);
        var dtos = _mapper.Map<IEnumerable<JobListingDto>>(jobs);
        return Ok(ApiResponse<IEnumerable<JobListingDto>>.Ok(dtos, "Jobs list retrieved successfully."));
    }

    [HttpDelete("jobs/{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteJob(Guid id, CancellationToken cancellationToken)
    {
        var job = await _unitOfWork.JobListings.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Job listing not found.");

        _unitOfWork.JobListings.Remove(job);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(null, "Job listing deleted successfully."));
    }

    [HttpGet("companies")]
    public async Task<ActionResult<ApiResponse<IEnumerable<CompanyDto>>>> GetCompanies(CancellationToken cancellationToken)
    {
        var companies = await _unitOfWork.Companies.ListAsync(cancellationToken: cancellationToken);
        var dtos = _mapper.Map<IEnumerable<CompanyDto>>(companies);
        return Ok(ApiResponse<IEnumerable<CompanyDto>>.Ok(dtos, "Companies list retrieved successfully."));
    }

    [HttpDelete("companies/{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteCompany(Guid id, CancellationToken cancellationToken)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Company not found.");

        _unitOfWork.Companies.Remove(company);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(null, "Company deleted successfully."));
    }
}

public class AdminUpdateUserRequest
{
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsSuspended { get; set; }
    public AdminUserProfileUpdateRequest? Profile { get; set; }
}

public class AdminUserProfileUpdateRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Headline { get; set; }
}
