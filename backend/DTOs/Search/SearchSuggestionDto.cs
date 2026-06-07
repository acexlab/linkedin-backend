namespace ProLink.Application.DTOs.Search;

public class SearchSuggestionDto
{
    public string Text { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int ResultCount { get; set; }
}
