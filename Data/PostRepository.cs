using Microsoft.EntityFrameworkCore;
using ProLink.Domain.Entities;
using ProLink.Infrastructure.Data;
using ProLink.Infrastructure.Repositories.Interfaces;

namespace ProLink.Infrastructure.Repositories;

public class PostRepository : GenericRepository<Post>, IPostRepository
{
    public PostRepository(ProLinkDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Post>> GetFeedPostsAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .Include(p => p.Author)
            .ThenInclude(a => a.UserProfile)
            .Include(p => p.Media)
            .Include(p => p.Reactions)
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<Post?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.Author)
            .ThenInclude(a => a.UserProfile)
            .Include(p => p.Media)
            .Include(p => p.Reactions)
            .Include(p => p.Comments)
            .Include(p => p.Poll)
            .ThenInclude(poll => poll!.Options)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Post>> GetByAuthorIdAsync(string authorId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .Where(p => p.AuthorId == authorId)
            .Include(p => p.Media)
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
}
