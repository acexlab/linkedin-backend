using ProLink.Application.DTOs.Search;

namespace ProLink.Application.Services.Interfaces;

public interface ISearchService
{
    Task<IReadOnlyList<SearchResultDto>> SearchAsync(string query, string? type = null, int limit = 20, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SearchSuggestionDto>> GetSuggestionsAsync(string query, CancellationToken cancellationToken = default);
}
