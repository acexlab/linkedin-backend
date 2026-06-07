using ProLink.Domain.Common;
using ProLink.Domain.Enums;

namespace ProLink.Domain.Entities;

public class Post : BaseEntity
{
    public string AuthorId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public PostType PostType { get; set; }
    public PostPrivacy Privacy { get; set; }
    public bool IsEdited { get; set; }
    public Guid? OriginalPostId { get; set; }
    public Guid? CompanyId { get; set; }

    public User Author { get; set; } = null!;
    public Post? OriginalPost { get; set; }
    public Company? Company { get; set; }
    public ICollection<Post> SharedPosts { get; set; } = new List<Post>();
    public ICollection<PostMedia> Media { get; set; } = new List<PostMedia>();
    public ICollection<PostReaction> Reactions { get; set; } = new List<PostReaction>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<SavedPost> SavedByUsers { get; set; } = new List<SavedPost>();
    public ICollection<PostHashtag> PostHashtags { get; set; } = new List<PostHashtag>();
    public Poll? Poll { get; set; }
}
