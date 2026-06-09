using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Repositories.Interfaces;

public interface IPostRepository : IGenericRepository<Post>
{
    Task<IReadOnlyList<Post>> GetFeedPostsAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Post?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Post>> GetByAuthorIdAsync(string authorId, int page, int pageSize, CancellationToken cancellationToken = default);
}
