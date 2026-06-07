using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProLink.Application.Common.Exceptions;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Jobs;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Entities;
using ProLink.Domain.Enums;
using System.Security.Claims;

namespace ProLink.API.Controllers;

[Authorize]
[Route("api/jobs")]
[ApiController]
public class JobsController : ApiControllerBase
{
    private readonly IJobService _jobService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public JobsController(IJobService jobService, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _jobService = jobService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<JobListingDto>>>> SearchJobs([FromQuery] string? query, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _jobService.SearchJobsAsync(query, page, pageSize, cancellationToken);
        return OkResponse(result, "Jobs search completed.");
    }

    [HttpGet("{jobId}")]
    public async Task<ActionResult<ApiResponse<JobListingDto>>> GetJob(Guid jobId, CancellationToken cancellationToken)
    {
        var result = await _jobService.GetJobAsync(jobId, cancellationToken);
        return OkResponse(result, "Job details retrieved successfully.");
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<JobListingDto>>> CreateJob([FromBody] CreateJobRequest request, CancellationToken cancellationToken)
    {
        var result = await _jobService.CreateJobAsync(UserId, request, cancellationToken);
        return CreatedResponse(nameof(GetJob), new { jobId = result.Id }, result, "Job created successfully.");
    }

    [HttpPut("{jobId}")]
    public async Task<ActionResult<ApiResponse<JobListingDto>>> EditJob(Guid jobId, [FromBody] UpdateJobRequest request, CancellationToken cancellationToken)
    {
        var job = await _unitOfWork.JobListings.GetByIdAsync(jobId, cancellationToken)
            ?? throw new NotFoundException("Job listing not found.");

        if (job.PostedById != UserId)
            throw new UnauthorizedException("You cannot edit this job listing.");

        job.Title = request.Title;
        job.Description = request.Description;
        job.Location = request.Location;
        job.JobType = request.JobType;
        job.ExperienceLevel = request.ExperienceLevel;
        job.SalaryMin = request.SalaryMin;
        job.SalaryMax = request.SalaryMax;
        job.IsRemote = request.IsRemote;
        job.IsActive = request.IsActive;
        job.ExpiresAt = request.ExpiresAt;
        job.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.JobListings.Update(job);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = await _jobService.GetJobAsync(jobId, cancellationToken);
        return Ok(ApiResponse<JobListingDto>.Ok(dto, "Job listing updated successfully."));
    }

    [HttpDelete("{jobId}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteJob(Guid jobId, CancellationToken cancellationToken)
    {
        var job = await _unitOfWork.JobListings.GetByIdAsync(jobId, cancellationToken)
            ?? throw new NotFoundException("Job listing not found.");

        if (job.PostedById != UserId)
            throw new UnauthorizedException("You cannot delete this job listing.");

        _unitOfWork.JobListings.Remove(job);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(null, "Job listing deleted successfully."));
    }

    [HttpGet("company/{companyId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<JobListingDto>>>> GetCompanyJobs(Guid companyId, CancellationToken cancellationToken)
    {
        var jobs = await _unitOfWork.JobListings.ListAsync(j => j.CompanyId == companyId, cancellationToken);
        var dtos = new List<JobListingDto>();
        foreach (var job in jobs)
        {
            dtos.Add(await _jobService.GetJobAsync(job.Id, cancellationToken));
        }

        return Ok(ApiResponse<IEnumerable<JobListingDto>>.Ok(dtos, "Company job listings retrieved."));
    }

    [HttpPost("{jobId}/apply")]
    public async Task<ActionResult<ApiResponse<ApplicationDto>>> Apply(Guid jobId, [FromBody] ApplyJobRequest request, CancellationToken cancellationToken)
    {
        var result = await _jobService.ApplyAsync(UserId, jobId, request, cancellationToken);
        return OkResponse(result, "Application submitted successfully.");
    }

    [HttpDelete("{jobId}/apply")]
    public async Task<ActionResult<ApiResponse<object>>> WithdrawApplication(Guid jobId, CancellationToken cancellationToken)
    {
        var applications = await _unitOfWork.JobApplications.ListAsync(
            a => a.JobId == jobId && a.ApplicantId == UserId,
            cancellationToken);

        var application = applications.FirstOrDefault()
            ?? throw new NotFoundException("Job application not found.");

        _unitOfWork.JobApplications.Remove(application);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(null, "Job application withdrawn successfully."));
    }

    [HttpGet("applications/me")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ApplicationDto>>>> GetMyApplications(CancellationToken cancellationToken)
    {
        var applications = await _unitOfWork.JobApplications.ListAsync(
            a => a.ApplicantId == UserId,
            cancellationToken);

        var dtos = _mapper.Map<IEnumerable<ApplicationDto>>(applications);
        return Ok(ApiResponse<IEnumerable<ApplicationDto>>.Ok(dtos, "My applications retrieved successfully."));
    }

    [HttpPut("applications/{applicationId}/status")]
    public async Task<ActionResult<ApiResponse<ApplicationDto>>> UpdateApplicationStatus(Guid applicationId, [FromBody] UpdateApplicationStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _jobService.UpdateApplicationStatusAsync(UserId, applicationId, request, cancellationToken);
        return OkResponse(result, "Job application status updated successfully.");
    }

    [HttpGet("{jobId}/applications")]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<ApplicationDto>>>> GetApplicationsForJob(Guid jobId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _jobService.GetApplicationsForJobAsync(UserId, jobId, page, pageSize, cancellationToken);
        return OkResponse(result, "Job applications retrieved successfully.");
    }

    [HttpGet("{jobId}/applicants")]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<ApplicationDto>>>> GetApplicantsForJobAlias(Guid jobId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        return await GetApplicationsForJob(jobId, page, pageSize, cancellationToken);
    }

    [HttpPost("{jobId}/save")]
    public async Task<ActionResult<ApiResponse<object>>> SaveJob(Guid jobId, CancellationToken cancellationToken)
    {
        var job = await _unitOfWork.JobListings.GetByIdAsync(jobId, cancellationToken)
            ?? throw new NotFoundException("Job listing not found.");

        var existingSave = await _unitOfWork.SavedJobs.ListAsync(
            sj => sj.UserId == UserId && sj.JobId == jobId,
            cancellationToken);

        if (existingSave.Any())
            throw new ConflictException("Job listing is already saved.");

        var savedJob = new SavedJob
        {
            Id = Guid.NewGuid(),
            UserId = UserId,
            JobId = jobId,
            SavedAt = DateTime.UtcNow
        };

        await _unitOfWork.SavedJobs.AddAsync(savedJob, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(null, "Job listing saved successfully."));
    }

    [HttpDelete("{jobId}/save")]
    public async Task<ActionResult<ApiResponse<object>>> UnsaveJob(Guid jobId, CancellationToken cancellationToken)
    {
        var existingSave = await _unitOfWork.SavedJobs.ListAsync(
            sj => sj.UserId == UserId && sj.JobId == jobId,
            cancellationToken);

        var saved = existingSave.FirstOrDefault()
            ?? throw new NotFoundException("Saved job listing not found.");

        _unitOfWork.SavedJobs.Remove(saved);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(null, "Job listing unsaved successfully."));
    }

    [HttpGet("open-to-work")]
    public async Task<ActionResult<ApiResponse<object>>> GetOpenToWork(CancellationToken cancellationToken)
    {
        var profile = (await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == UserId, cancellationToken)).FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        return Ok(ApiResponse<object>.Ok(new { openToWork = profile.OpenToWork }, "Open to work status retrieved."));
    }

    [HttpPost("open-to-work")]
    public async Task<ActionResult<ApiResponse<object>>> EnableOpenToWork(CancellationToken cancellationToken)
    {
        var profile = (await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == UserId, cancellationToken)).FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        profile.OpenToWork = true;
        _unitOfWork.UserProfiles.Update(profile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { openToWork = true }, "Open to work enabled."));
    }

    [HttpDelete("open-to-work")]
    public async Task<ActionResult<ApiResponse<object>>> DisableOpenToWork(CancellationToken cancellationToken)
    {
        var profile = (await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == UserId, cancellationToken)).FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        profile.OpenToWork = false;
        _unitOfWork.UserProfiles.Update(profile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { openToWork = false }, "Open to work disabled."));
    }

    [HttpPut("open-to-work")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateOpenToWork([FromBody] OpenToWorkRequest request, CancellationToken cancellationToken)
    {
        var profile = (await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == UserId, cancellationToken)).FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        profile.OpenToWork = request.OpenToWork;
        _unitOfWork.UserProfiles.Update(profile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { openToWork = profile.OpenToWork }, "Open to work updated."));
    }

    [HttpPost("/api/recruiter/hiring")]
    public async Task<ActionResult<ApiResponse<object>>> EnableHiring(CancellationToken cancellationToken)
    {
        var profile = (await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == UserId, cancellationToken)).FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        profile.IsHiring = true;
        _unitOfWork.UserProfiles.Update(profile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { isHiring = true }, "Hiring badge enabled."));
    }

    [HttpDelete("/api/recruiter/hiring")]
    public async Task<ActionResult<ApiResponse<object>>> DisableHiring(CancellationToken cancellationToken)
    {
        var profile = (await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == UserId, cancellationToken)).FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        profile.IsHiring = false;
        _unitOfWork.UserProfiles.Update(profile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(new { isHiring = false }, "Hiring badge disabled."));
    }

    [HttpGet("/api/recruiter/dashboard")]
    public async Task<ActionResult<ApiResponse<object>>> GetRecruiterDashboard(CancellationToken cancellationToken)
    {
        var jobs = await _unitOfWork.JobListings.ListAsync(j => j.PostedById == UserId, cancellationToken);
        var jobIds = jobs.Select(j => j.Id).ToList();

        var totalApplicationsCount = await _unitOfWork.JobApplications.Query()
            .CountAsync(a => jobIds.Contains(a.JobId), cancellationToken);

        var activeJobsCount = jobs.Count(j => j.IsActive);

        return Ok(ApiResponse<object>.Ok(new
        {
            totalJobsPosted = jobs.Count,
            activeJobsCount = activeJobsCount,
            totalApplicationsReceived = totalApplicationsCount
        }, "Recruiter statistics retrieved."));
    }
}

public class UpdateJobRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Location { get; set; }
    public JobType JobType { get; set; }
    public ExperienceLevel ExperienceLevel { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public bool IsRemote { get; set; }
    public bool IsActive { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

public class OpenToWorkRequest
{
    public bool OpenToWork { get; set; }
}
