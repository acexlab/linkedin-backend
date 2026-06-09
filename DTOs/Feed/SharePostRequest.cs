using ProLink.Domain.Enums;

namespace ProLink.Application.DTOs.Feed;

public class SharePostRequest
{
    public Guid OriginalPostId { get; set; }
    public string? Content { get; set; }
    public PostPrivacy Privacy { get; set; } = PostPrivacy.Public;
}
