using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProLink.Application.Common.Exceptions;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Companies;
using ProLink.Application.DTOs.Feed;
using ProLink.Application.DTOs.User;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using System.Security.Claims;

namespace ProLink.API.Controllers;

[Authorize]
[Route("api/companies")]
[ApiController]
public class CompaniesController : ApiControllerBase
{
    private readonly ICompanyService _companyService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IFeedService _feedService;

    public CompaniesController(
        ICompanyService companyService, 
        IUnitOfWork unitOfWork, 
        IMapper mapper, 
        IFeedService feedService)
    {
        _companyService = companyService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _feedService = feedService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<CompanyDto>>>> SearchCompanies([FromQuery] string? query, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _companyService.SearchCompaniesAsync(query, page, pageSize, cancellationToken);
        return OkResponse(result, "Companies search completed.");
    }

    [HttpGet("{companyId}")]
    public async Task<ActionResult<ApiResponse<CompanyDto>>> GetCompany(Guid companyId, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyAsync(companyId, cancellationToken);
        return OkResponse(result, "Company retrieved successfully.");
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CompanyDto>>> CreateCompany([FromBody] CreateCompanyRequest request, CancellationToken cancellationToken)
    {
        var result = await _companyService.CreateCompanyAsync(UserId, request, cancellationToken);
        return CreatedResponse(nameof(GetCompany), new { companyId = result.Id }, result, "Company created successfully.");
    }

    [HttpPut("{companyId}")]
    public async Task<ActionResult<ApiResponse<CompanyDto>>> UpdateCompany(Guid companyId, [FromBody] UpdateCompanyRequest request, CancellationToken cancellationToken)
    {
        var result = await _companyService.UpdateCompanyAsync(UserId, companyId, request, cancellationToken);
        return OkResponse(result, "Company updated successfully.");
    }

    [HttpDelete("{companyId}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteCompany(Guid companyId, CancellationToken cancellationToken)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(companyId, cancellationToken)
            ?? throw new NotFoundException("Company not found.");

        var admins = await _unitOfWork.CompanyAdmins.ListAsync(
            a => a.CompanyId == companyId && a.UserId == UserId,
            cancellationToken);

        var isAuthorized = company.CreatedById == UserId || admins.Any();

        if (!isAuthorized)
            throw new UnauthorizedException("You do not have permission to delete this company.");

        _unitOfWork.Companies.Remove(company);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(null, "Company deleted successfully."));
    }

    [HttpGet("{companyId}/employees")]
    public async Task<ActionResult<ApiResponse<IEnumerable<UserProfileDto>>>> GetEmployees(Guid companyId, CancellationToken cancellationToken)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(companyId, cancellationToken)
            ?? throw new NotFoundException("Company not found.");

        var companyName = company.Name.ToLower();
        var userIds = await _unitOfWork.UserExperiences.Query()
            .Where(e => e.Company.ToLower() == companyName && e.IsCurrent)
            .Select(e => e.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var profiles = await _unitOfWork.UserProfiles.Query()
            .Where(p => userIds.Contains(p.UserId))
            .ToListAsync(cancellationToken);

        var dtos = _mapper.Map<IEnumerable<UserProfileDto>>(profiles);
        return Ok(ApiResponse<IEnumerable<UserProfileDto>>.Ok(dtos, "Company employees retrieved successfully."));
    }

    [HttpGet("{companyId}/posts")]
    public async Task<ActionResult<ApiResponse<IEnumerable<PostDto>>>> GetCompanyPosts(Guid companyId, CancellationToken cancellationToken)
    {
        var posts = await _unitOfWork.Posts.Query()
            .Where(p => p.CompanyId == companyId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        var dtos = new List<PostDto>();
        foreach (var post in posts)
        {
            dtos.Add(await _feedService.GetPostAsync(post.Id, cancellationToken));
        }

        return Ok(ApiResponse<IEnumerable<PostDto>>.Ok(dtos, "Company posts retrieved successfully."));
    }

    [HttpPost("{companyId}/follow")]
    public async Task<ActionResult<ApiResponse<object>>> FollowCompany(Guid companyId, CancellationToken cancellationToken)
    {
        await _companyService.FollowCompanyAsync(UserId, companyId, cancellationToken);
        return OkResponse<object>(null, "Successfully followed company.");
    }

    [HttpDelete("{companyId}/follow")]
    public async Task<ActionResult<ApiResponse<object>>> UnfollowCompany(Guid companyId, CancellationToken cancellationToken)
    {
        await _companyService.UnfollowCompanyAsync(UserId, companyId, cancellationToken);
        return OkResponse<object>(null, "Successfully unfollowed company.");
    }
}
