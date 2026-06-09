using Microsoft.EntityFrameworkCore;
using ProLink.Domain.Entities;
using ProLink.Domain.Enums;

namespace ProLink.Infrastructure.Data.Seeders;

public static class SampleDataSeeder
{
    public static async Task SeedAsync(ProLinkDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Hashtags.AnyAsync(cancellationToken))
        {
            return;
        }

        var admin = await context.Users.FirstOrDefaultAsync(u => u.Email == "admin@linkedin.com", cancellationToken);
        if (admin is null)
        {
            return;
        }

        var hashtag = new Hashtag
        {
            Id = Guid.NewGuid(),
            Name = "linkedin",
            PostCount = 1,
            CreatedAt = DateTime.UtcNow
        };

        var post = new Post
        {
            Id = Guid.NewGuid(),
            AuthorId = admin.Id,
            Content = "Welcome to LinkedIn! Connect, share, and grow your professional network.",
            PostType = PostType.Text,
            Privacy = PostPrivacy.Public,
            CreatedAt = DateTime.UtcNow
        };

        context.Hashtags.Add(hashtag);
        context.Posts.Add(post);
        context.PostHashtags.Add(new PostHashtag
        {
            Id = Guid.NewGuid(),
            PostId = post.Id,
            HashtagId = hashtag.Id,
            CreatedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync(cancellationToken);
    }
}
