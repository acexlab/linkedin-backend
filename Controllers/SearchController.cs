using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Search;
using ProLink.Application.Services.Interfaces;

namespace ProLink.API.Controllers;

[Authorize]
[Route("api/search")]
[ApiController]
public class SearchController : ApiControllerBase
{
    private readonly ISearchService _searchService;

    public SearchController(ISearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SearchResultDto>>>> Search([FromQuery] string query, [FromQuery] string? type = null, [FromQuery] int limit = 20, CancellationToken cancellationToken = default)
    {
        var result = await _searchService.SearchAsync(query, type, limit, cancellationToken);
        return OkResponse(result, "Search completed successfully.");
    }

    [HttpGet("suggestions")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SearchSuggestionDto>>>> GetSuggestions([FromQuery] string query, CancellationToken cancellationToken)
    {
        var result = await _searchService.GetSuggestionsAsync(query, cancellationToken);
        return OkResponse(result, "Search suggestions retrieved successfully.");
    }

    [HttpGet("people")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SearchResultDto>>>> SearchPeople([FromQuery] string query, [FromQuery] int limit = 20, CancellationToken cancellationToken = default)
    {
        var result = await _searchService.SearchAsync(query, "user", limit, cancellationToken);
        return OkResponse(result, "People search completed successfully.");
    }

    [HttpGet("companies")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SearchResultDto>>>> SearchCompanies([FromQuery] string query, [FromQuery] int limit = 20, CancellationToken cancellationToken = default)
    {
        var result = await _searchService.SearchAsync(query, "company", limit, cancellationToken);
        return OkResponse(result, "Companies search completed successfully.");
    }

    [HttpGet("jobs")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SearchResultDto>>>> SearchJobs([FromQuery] string query, [FromQuery] int limit = 20, CancellationToken cancellationToken = default)
    {
        var result = await _searchService.SearchAsync(query, "job", limit, cancellationToken);
        return OkResponse(result, "Jobs search completed successfully.");
    }
}
