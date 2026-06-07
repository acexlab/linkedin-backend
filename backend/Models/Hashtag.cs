using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class Hashtag : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int PostCount { get; set; }

    public ICollection<PostHashtag> PostHashtags { get; set; } = new List<PostHashtag>();
}
