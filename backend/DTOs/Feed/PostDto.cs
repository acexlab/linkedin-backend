using ProLink.Domain.Enums;

namespace ProLink.Application.DTOs.Feed;

public class PostDto
{
    public Guid Id { get; set; }
    public string AuthorId { get; set; } = string.Empty;
    public string? AuthorName { get; set; }
    public string? AuthorPhotoUrl { get; set; }
    public string Content { get; set; } = string.Empty;
    public PostType PostType { get; set; }
    public PostPrivacy Privacy { get; set; }
    public bool IsEdited { get; set; }
    public Guid? OriginalPostId { get; set; }
    public Guid? CompanyId { get; set; }
    public DateTime CreatedAt { get; set; }
    public int ReactionCount { get; set; }
    public int CommentCount { get; set; }
    public IEnumerable<PostMediaDto> Media { get; set; } = Array.Empty<PostMediaDto>();
}

public class PostMediaDto
{
    public Guid Id { get; set; }
    public MediaType MediaType { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public int OrderIndex { get; set; }
}
