using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Feed;
using ProLink.Application.DTOs.Jobs;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using System.Security.Claims;

namespace ProLink.API.Controllers;

[Authorize]
[Route("api/saved")]
[ApiController]
public class SavedController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IFeedService _feedService;
    private readonly IJobService _jobService;

    public SavedController(IUnitOfWork unitOfWork, IMapper mapper, IFeedService feedService, IJobService jobService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _feedService = feedService;
        _jobService = jobService;
    }

    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<SavedItemsResponse>>> GetSavedItems(CancellationToken cancellationToken)
    {
        // Get Saved Posts
        var savedPosts = await _unitOfWork.SavedPosts.Query()
            .Where(sp => sp.UserId == UserId)
            .OrderByDescending(sp => sp.SavedAt)
            .ToListAsync(cancellationToken);

        var postDtos = new List<PostDto>();
        foreach (var sp in savedPosts)
        {
            try
            {
                var postDto = await _feedService.GetPostAsync(sp.PostId, cancellationToken);
                postDtos.Add(postDto);
            }
            catch
            {
                // If a post is deleted, ignore it
            }
        }

        // Get Saved Jobs
        var savedJobs = await _unitOfWork.SavedJobs.Query()
            .Where(sj => sj.UserId == UserId)
            .OrderByDescending(sj => sj.SavedAt)
            .ToListAsync(cancellationToken);

        var jobDtos = new List<JobListingDto>();
        foreach (var sj in savedJobs)
        {
            try
            {
                var jobDto = await _jobService.GetJobAsync(sj.JobId, cancellationToken);
                jobDtos.Add(jobDto);
            }
            catch
            {
                // If job is deleted, ignore it
            }
        }

        var response = new SavedItemsResponse
        {
            Posts = postDtos,
            Jobs = jobDtos
        };

        return Ok(ApiResponse<SavedItemsResponse>.Ok(response, "Saved items retrieved successfully."));
    }
}

public class SavedItemsResponse
{
    public IEnumerable<PostDto> Posts { get; set; } = Enumerable.Empty<PostDto>();
    public IEnumerable<JobListingDto> Jobs { get; set; } = Enumerable.Empty<JobListingDto>();
}
