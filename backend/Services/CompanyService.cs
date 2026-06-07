using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ProLink.Application.Common.Exceptions;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Companies;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Entities;
using ProLink.Domain.Enums;

namespace ProLink.Application.Services;

public class CompanyService : ICompanyService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CompanyService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CompanyDto> GetCompanyAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(companyId, cancellationToken)
            ?? throw new NotFoundException("Company not found.");
        return await MapCompanyAsync(company, cancellationToken);
    }

    public async Task<CompanyDto> CreateCompanyAsync(string userId, CreateCompanyRequest request, CancellationToken cancellationToken = default)
    {
        var company = new Company
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Industry = request.Industry,
            Size = request.Size,
            Website = request.Website,
            Description = request.Description,
            Founded = request.Founded,
            Headquarters = request.Headquarters,
            CreatedById = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Companies.AddAsync(company, cancellationToken);
        await _unitOfWork.CompanyAdmins.AddAsync(new CompanyAdmin
        {
            Id = Guid.NewGuid(),
            CompanyId = company.Id,
            UserId = userId,
            Role = CompanyAdminRole.Admin,
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await MapCompanyAsync(company, cancellationToken);
    }

    public async Task<CompanyDto> UpdateCompanyAsync(string userId, Guid companyId, UpdateCompanyRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureCompanyAdminAsync(userId, companyId, cancellationToken);
        var company = await _unitOfWork.Companies.GetByIdAsync(companyId, cancellationToken)
            ?? throw new NotFoundException("Company not found.");

        if (request.Name is not null) company.Name = request.Name;
        if (request.LogoUrl is not null) company.LogoUrl = request.LogoUrl;
        if (request.BannerUrl is not null) company.BannerUrl = request.BannerUrl;
        if (request.Industry is not null) company.Industry = request.Industry;
        if (request.Size is not null) company.Size = request.Size;
        if (request.Website is not null) company.Website = request.Website;
        if (request.Description is not null) company.Description = request.Description;
        if (request.Founded.HasValue) company.Founded = request.Founded;
        if (request.Headquarters is not null) company.Headquarters = request.Headquarters;
        company.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Companies.Update(company);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await MapCompanyAsync(company, cancellationToken);
    }

    public async Task FollowCompanyAsync(string userId, Guid companyId, CancellationToken cancellationToken = default)
    {
        _ = await _unitOfWork.Companies.GetByIdAsync(companyId, cancellationToken)
            ?? throw new NotFoundException("Company not found.");

        var existing = await _unitOfWork.CompanyFollowers.ListAsync(
            f => f.CompanyId == companyId && f.UserId == userId, cancellationToken);
        if (existing.Count > 0)
            return;

        await _unitOfWork.CompanyFollowers.AddAsync(new CompanyFollower
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            UserId = userId,
            FollowedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task UnfollowCompanyAsync(string userId, Guid companyId, CancellationToken cancellationToken = default)
    {
        var followers = await _unitOfWork.CompanyFollowers.ListAsync(
            f => f.CompanyId == companyId && f.UserId == userId, cancellationToken);
        foreach (var follower in followers)
            _unitOfWork.CompanyFollowers.Remove(follower);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PaginatedResponse<CompanyDto>> SearchCompaniesAsync(string? query, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var companies = _unitOfWork.Companies.Query();
        if (!string.IsNullOrWhiteSpace(query))
        {
            var q = query.Trim().ToLowerInvariant();
            companies = companies.Where(c =>
                c.Name.ToLower().Contains(q) ||
                (c.Industry != null && c.Industry.ToLower().Contains(q)));
        }

        companies = companies.OrderByDescending(c => c.CreatedAt);
        var total = await companies.CountAsync(cancellationToken);
        var items = await companies.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        var dtos = new List<CompanyDto>();
        foreach (var company in items)
            dtos.Add(await MapCompanyAsync(company, cancellationToken));

        return new PaginatedResponse<CompanyDto>
        {
            Items = dtos,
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

    private async Task<CompanyDto> MapCompanyAsync(Company company, CancellationToken cancellationToken)
    {
        var dto = _mapper.Map<CompanyDto>(company);
        dto.FollowerCount = await _unitOfWork.CompanyFollowers.Query()
            .CountAsync(f => f.CompanyId == company.Id, cancellationToken);
        return dto;
    }
}
