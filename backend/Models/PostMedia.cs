using ProLink.Domain.Common;
using ProLink.Domain.Enums;

namespace ProLink.Domain.Entities;

public class PostMedia : BaseEntity
{
    public Guid PostId { get; set; }
    public MediaType MediaType { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public int OrderIndex { get; set; }

    public Post Post { get; set; } = null!;
}
