using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Companies;

namespace ProLink.Application.Services.Interfaces;

public interface ICompanyService
{
    Task<CompanyDto> GetCompanyAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<CompanyDto> CreateCompanyAsync(string userId, CreateCompanyRequest request, CancellationToken cancellationToken = default);
    Task<CompanyDto> UpdateCompanyAsync(string userId, Guid companyId, UpdateCompanyRequest request, CancellationToken cancellationToken = default);
    Task FollowCompanyAsync(string userId, Guid companyId, CancellationToken cancellationToken = default);
    Task UnfollowCompanyAsync(string userId, Guid companyId, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<CompanyDto>> SearchCompaniesAsync(string? query, int page, int pageSize, CancellationToken cancellationToken = default);
}
