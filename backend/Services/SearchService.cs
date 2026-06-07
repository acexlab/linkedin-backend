using Microsoft.EntityFrameworkCore;
using ProLink.Application.DTOs.Search;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;

namespace ProLink.Application.Services;

public class SearchService : ISearchService
{
    private readonly IUnitOfWork _unitOfWork;

    public SearchService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<SearchResultDto>> SearchAsync(string query, string? type = null, int limit = 20, CancellationToken cancellationToken = default)
    {
        var q = query.Trim().ToLowerInvariant();
        var results = new List<SearchResultDto>();

        if (type is null or "user" or "profile")
        {
            var profiles = await _unitOfWork.UserProfiles.Query()
                .Where(p =>
                    p.FirstName.ToLower().Contains(q) ||
                    p.LastName.ToLower().Contains(q) ||
                    (p.Headline != null && p.Headline.ToLower().Contains(q)))
                .Take(limit)
                .ToListAsync(cancellationToken);

            results.AddRange(profiles.Select(p => new SearchResultDto
            {
                EntityType = "user",
                EntityId = p.UserId,
                Title = $"{p.FirstName} {p.LastName}".Trim(),
                Subtitle = p.Headline,
                ImageUrl = p.ProfilePhotoUrl,
                Url = $"/profile/{p.ProfileUrl ?? p.UserId}"
            }));
        }

        if (type is null or "company")
        {
            var companies = await _unitOfWork.Companies.Query()
                .Where(c => c.Name.ToLower().Contains(q))
                .Take(limit)
                .ToListAsync(cancellationToken);

            results.AddRange(companies.Select(c => new SearchResultDto
            {
                EntityType = "company",
                EntityId = c.Id.ToString(),
                Title = c.Name,
                Subtitle = c.Industry,
                ImageUrl = c.LogoUrl,
                Url = $"/companies/{c.Id}"
            }));
        }

        if (type is null or "job")
        {
            var jobs = await _unitOfWork.JobListings.Query()
                .Where(j => j.IsActive && (j.Title.ToLower().Contains(q) || j.Description.ToLower().Contains(q)))
                .Take(limit)
                .ToListAsync(cancellationToken);

            results.AddRange(jobs.Select(j => new SearchResultDto
            {
                EntityType = "job",
                EntityId = j.Id.ToString(),
                Title = j.Title,
                Subtitle = j.Location,
                Url = $"/jobs/{j.Id}"
            }));
        }

        return results.Take(limit).ToList();
    }

    public async Task<IReadOnlyList<SearchSuggestionDto>> GetSuggestionsAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Array.Empty<SearchSuggestionDto>();

        var q = query.Trim().ToLowerInvariant();
        var suggestions = new List<SearchSuggestionDto>();

        var userCount = await _unitOfWork.UserProfiles.Query()
            .CountAsync(p => p.FirstName.ToLower().Contains(q) || p.LastName.ToLower().Contains(q), cancellationToken);
        if (userCount > 0)
            suggestions.Add(new SearchSuggestionDto { Text = query, Category = "People", ResultCount = userCount });

        var companyCount = await _unitOfWork.Companies.Query()
            .CountAsync(c => c.Name.ToLower().Contains(q), cancellationToken);
        if (companyCount > 0)
            suggestions.Add(new SearchSuggestionDto { Text = query, Category = "Companies", ResultCount = companyCount });

        var jobCount = await _unitOfWork.JobListings.Query()
            .CountAsync(j => j.IsActive && j.Title.ToLower().Contains(q), cancellationToken);
        if (jobCount > 0)
            suggestions.Add(new SearchSuggestionDto { Text = query, Category = "Jobs", ResultCount = jobCount });

        return suggestions;
    }
}
