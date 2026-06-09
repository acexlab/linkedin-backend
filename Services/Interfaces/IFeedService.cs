using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Feed;
using ProLink.Domain.Enums;

namespace ProLink.Application.Services.Interfaces;

public interface IFeedService
{
    Task<PaginatedResponse<PostDto>> GetFeedAsync(string userId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<PostDto> GetPostAsync(Guid postId, CancellationToken cancellationToken = default);
    Task<PostDto> CreatePostAsync(string userId, CreatePostRequest request, CancellationToken cancellationToken = default);
    Task<PostDto> SharePostAsync(string userId, SharePostRequest request, CancellationToken cancellationToken = default);
    Task DeletePostAsync(string userId, Guid postId, CancellationToken cancellationToken = default);
    Task<CommentDto> AddCommentAsync(string userId, Guid postId, CreateCommentRequest request, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<CommentDto>> GetCommentsAsync(Guid postId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ReactionDto> AddReactionAsync(string userId, Guid postId, ReactionType reactionType, CancellationToken cancellationToken = default);
    Task RemoveReactionAsync(string userId, Guid postId, CancellationToken cancellationToken = default);
}
