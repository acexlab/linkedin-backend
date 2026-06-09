using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ProLink.Application.Common.Exceptions;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Jobs;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Entities;
using ProLink.Domain.Enums;

namespace ProLink.Application.Services;

public class JobService : IJobService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;
    private readonly IEmailService _emailService;

    public JobService(IUnitOfWork unitOfWork, IMapper mapper, INotificationService notificationService, IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _notificationService = notificationService;
        _emailService = emailService;
    }

    public async Task<PaginatedResponse<JobListingDto>> SearchJobsAsync(string? query, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var jobs = _unitOfWork.JobListings.Query().Where(j => j.IsActive);
        if (!string.IsNullOrWhiteSpace(query))
        {
            var q = query.Trim().ToLowerInvariant();
            jobs = jobs.Where(j =>
                j.Title.ToLower().Contains(q) ||
                j.Description.ToLower().Contains(q) ||
                (j.Location != null && j.Location.ToLower().Contains(q)));
        }

        jobs = jobs.OrderByDescending(j => j.CreatedAt);
        var total = await jobs.CountAsync(cancellationToken);
        var items = await jobs.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        var dtos = new List<JobListingDto>();
        foreach (var job in items)
            dtos.Add(await MapJobAsync(job, cancellationToken));

        return new PaginatedResponse<JobListingDto>
        {
            Items = dtos,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<JobListingDto> GetJobAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        var job = await _unitOfWork.JobListings.GetByIdAsync(jobId, cancellationToken)
            ?? throw new NotFoundException("Job not found.");
        return await MapJobAsync(job, cancellationToken);
    }

    public async Task<JobListingDto> CreateJobAsync(string userId, CreateJobRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureCompanyAdminAsync(userId, request.CompanyId, cancellationToken);

        var job = new JobListing
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            PostedById = userId,
            Title = request.Title,
            Description = request.Description,
            Location = request.Location,
            JobType = request.JobType,
            ExperienceLevel = request.ExperienceLevel,
            SalaryMin = request.SalaryMin,
            SalaryMax = request.SalaryMax,
            IsRemote = request.IsRemote,
            IsActive = true,
            ExpiresAt = request.ExpiresAt,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.JobListings.AddAsync(job, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Match auto-apply profiles
        var autoApplyProfiles = await _unitOfWork.UserProfiles.ListAsync(
            p => p.AutoApplyEnabled, cancellationToken);

        foreach (var p in autoApplyProfiles)
        {
            if (p.UserId == userId) continue;

            bool matchesKeyword = string.IsNullOrWhiteSpace(p.AutoApplyKeyword) ||
                (job.Title != null && job.Title.Contains(p.AutoApplyKeyword, StringComparison.OrdinalIgnoreCase)) ||
                (job.Description != null && job.Description.Contains(p.AutoApplyKeyword, StringComparison.OrdinalIgnoreCase));

            bool matchesLocation = string.IsNullOrWhiteSpace(p.AutoApplyLocation) ||
                (job.Location != null && job.Location.Contains(p.AutoApplyLocation, StringComparison.OrdinalIgnoreCase));

            bool matchesJobType = string.IsNullOrWhiteSpace(p.AutoApplyJobType) ||
                (job.JobType.ToString().Replace("-", "").Replace(" ", "").Contains(
                    p.AutoApplyJobType.Replace("-", "").Replace(" ", ""), StringComparison.OrdinalIgnoreCase));

            if (matchesKeyword && matchesLocation && matchesJobType)
            {
                var existingApp = await _unitOfWork.JobApplications.ListAsync(
                    a => a.JobId == job.Id && a.ApplicantId == p.UserId, cancellationToken);

                if (existingApp.Count == 0)
                {
                    var application = new JobApplication
                    {
                        Id = Guid.NewGuid(),
                        JobId = job.Id,
                        ApplicantId = p.UserId,
                        ResumeUrl = "auto_applied_resume.pdf",
                        CoverLetter = "Automatically applied via LinkedIn Auto Job Applier.",
                        Status = ApplicationStatus.Applied,
                        AppliedAt = DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _unitOfWork.JobApplications.AddAsync(application, cancellationToken);

                    var user = await _unitOfWork.Users.GetByIdAsync(p.UserId, cancellationToken);
                    if (user != null)
                    {
                        await _notificationService.CreateNotificationAsync(
                            p.UserId,
                            NotificationType.JobAlert,
                            "Job Automatically Applied",
                            $"You were automatically applied to the new job listing: {job.Title}.",
                            userId,
                            job.Id,
                            "JobListing",
                            cancellationToken);

                        try
                        {
                            await _emailService.SendEmailAsync(
                                user.Email,
                                $"[Auto-Applied] Application submitted for {job.Title}",
                                $"Hello {p.FirstName},\n\nYour LinkedIn Auto Job Applier has automatically submitted an application on your behalf for the role: {job.Title}.\n\nLocation: {job.Location}\nType: {job.JobType}\n\nBest of luck!\nLinkedIn Team",
                                cancellationToken);
                        }
                        catch
                        {
                            // Fail silently if email fails
                        }
                    }
                }
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await MapJobAsync(job, cancellationToken);
    }

    public async Task<ApplicationDto> ApplyAsync(string userId, Guid jobId, ApplyJobRequest request, CancellationToken cancellationToken = default)
    {
        var job = await _unitOfWork.JobListings.GetByIdAsync(jobId, cancellationToken)
            ?? throw new NotFoundException("Job not found.");
        if (!job.IsActive)
            throw new ConflictException("Job is not accepting applications.");

        var existing = await _unitOfWork.JobApplications.ListAsync(
            a => a.JobId == jobId && a.ApplicantId == userId, cancellationToken);
        if (existing.Count > 0)
            throw new ConflictException("You have already applied to this job.");

        var application = new JobApplication
        {
            Id = Guid.NewGuid(),
            JobId = jobId,
            ApplicantId = userId,
            ResumeUrl = request.ResumeUrl,
            CoverLetter = request.CoverLetter,
            Status = ApplicationStatus.Applied,
            AppliedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.JobApplications.AddAsync(application, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await MapApplicationAsync(application, cancellationToken);
    }

    public async Task<ApplicationDto> UpdateApplicationStatusAsync(string userId, Guid applicationId, UpdateApplicationStatusRequest request, CancellationToken cancellationToken = default)
    {
        var application = await _unitOfWork.JobApplications.GetByIdAsync(applicationId, cancellationToken)
            ?? throw new NotFoundException("Application not found.");

        var job = await _unitOfWork.JobListings.GetByIdAsync(application.JobId, cancellationToken)
            ?? throw new NotFoundException("Job not found.");

        await EnsureCompanyAdminAsync(userId, job.CompanyId, cancellationToken);

        application.Status = request.Status;
        application.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.JobApplications.Update(application);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Candidate Notification
        await _notificationService.CreateNotificationAsync(
            application.ApplicantId,
            NotificationType.JobApplicationStatusChanged,
            "Job Application Status Update",
            $"Your application for the role '{job.Title}' has been {request.Status.ToString().ToLower()}.",
            userId,
            application.Id,
            nameof(JobApplication),
            cancellationToken);

        // Candidate Email
        try
        {
            var applicantUser = await _unitOfWork.Users.GetByIdAsync(application.ApplicantId, cancellationToken);
            if (applicantUser != null && !string.IsNullOrEmpty(applicantUser.Email))
            {
                var company = await _unitOfWork.Companies.GetByIdAsync(job.CompanyId, cancellationToken);
                var companyName = company != null ? company.Name : "the company";

                string emailSubject;
                string emailBody;

                if (request.Status != ApplicationStatus.Rejected)
                {
                    emailSubject = $"Congratulations! You have been shortlisted for {job.Title} at {companyName}";
                    emailBody = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px;'>
                        <h2 style='color: #0A66C2;'>You have been shortlisted!</h2>
                        <p>Hello,</p>
                        <p>We are pleased to inform you that you have been shortlisted for the <strong>{job.Title}</strong> position at <strong>{companyName}</strong>.</p>
                        <p>The hiring team will reach out to you soon regarding the next steps.</p>
                        <div style='margin-top: 25px;'>
                            <a href='http://localhost:4200/jobs' style='background-color: #0A66C2; color: white; padding: 10px 20px; text-decoration: none; border-radius: 20px; font-weight: bold; display: inline-block;'>View Job Dashboard</a>
                        </div>
                        <hr style='border: 0; border-top: 1px solid #e0e0e0; margin: 25px 0;' />
                        <p style='font-size: 12px; color: #777;'>You are receiving this email to keep you updated on your job application status on LinkedIn.</p>
                    </div>";
                }
                else
                {
                    emailSubject = $"Update on your application for {job.Title} at {companyName}";
                    emailBody = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px;'>
                        <h2 style='color: #CC1016;'>Job Application Update</h2>
                        <p>Hello,</p>
                        <p>Thank you for your interest in the <strong>{job.Title}</strong> position at <strong>{companyName}</strong>.</p>
                        <p>Unfortunately, we will not be moving forward with your application at this time.</p>
                        <p>We wish you all the best in your job search.</p>
                        <hr style='border: 0; border-top: 1px solid #e0e0e0; margin: 25px 0;' />
                        <p style='font-size: 12px; color: #777;'>You are receiving this email to keep you updated on your job application status on LinkedIn.</p>
                    </div>";
                }

                await _emailService.SendEmailAsync(
                    applicantUser.Email,
                    emailSubject,
                    emailBody,
                    cancellationToken
                );
            }
        }
        catch
        {
            // Do not fail the status update if email fails
        }

        return await MapApplicationAsync(application, cancellationToken);
    }

    public async Task<PaginatedResponse<ApplicationDto>> GetApplicationsForJobAsync(string userId, Guid jobId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var job = await _unitOfWork.JobListings.GetByIdAsync(jobId, cancellationToken)
            ?? throw new NotFoundException("Job not found.");
        await EnsureCompanyAdminAsync(userId, job.CompanyId, cancellationToken);

        var query = _unitOfWork.JobApplications.Query()
            .Where(a => a.JobId == jobId)
            .OrderByDescending(a => a.AppliedAt);

        var total = await query.CountAsync(cancellationToken);
        var applications = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        var items = new List<ApplicationDto>();
        foreach (var a in applications)
            items.Add(await MapApplicationAsync(a, cancellationToken));

        return new PaginatedResponse<ApplicationDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    private async Task EnsureCompanyAdminAsync(string userId, Guid companyId, CancellationToken cancellationToken)
    {
        var admins = await _unitOfWork.CompanyAdmins.ListAsync(
            a => a.CompanyId == companyId && a.UserId == userId, cancellationToken);
        if (admins.Count == 0)
            throw new UnauthorizedException("You are not authorized to manage this company.");
    }

    private async Task<JobListingDto> MapJobAsync(JobListing job, CancellationToken cancellationToken)
    {
        var dto = _mapper.Map<JobListingDto>(job);
        var company = await _unitOfWork.Companies.GetByIdAsync(job.CompanyId, cancellationToken);
        dto.CompanyName = company?.Name;
        dto.ApplicationCount = await _unitOfWork.JobApplications.Query()
            .CountAsync(a => a.JobId == job.Id, cancellationToken);
        return dto;
    }

    private async Task<ApplicationDto> MapApplicationAsync(JobApplication application, CancellationToken cancellationToken)
    {
        var dto = _mapper.Map<ApplicationDto>(application);
        var job = await _unitOfWork.JobListings.GetByIdAsync(application.JobId, cancellationToken);
        dto.JobTitle = job?.Title;
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == application.ApplicantId, cancellationToken);
        var profile = profiles.FirstOrDefault();
        if (profile is not null)
            dto.ApplicantName = $"{profile.FirstName} {profile.LastName}".Trim();
        return dto;
    }
}
