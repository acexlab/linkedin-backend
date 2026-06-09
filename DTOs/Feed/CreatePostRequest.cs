using ProLink.Domain.Enums;

namespace ProLink.Application.DTOs.Feed;

public class CreatePostRequest
{
    public string Content { get; set; } = string.Empty;
    public PostType PostType { get; set; } = PostType.Text;
    public PostPrivacy Privacy { get; set; } = PostPrivacy.Public;
    public Guid? CompanyId { get; set; }
    public IEnumerable<CreatePostMediaRequest>? Media { get; set; }
}

public class CreatePostMediaRequest
{
    public MediaType MediaType { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public int OrderIndex { get; set; }
}
