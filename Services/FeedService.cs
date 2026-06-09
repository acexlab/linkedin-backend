using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ProLink.Application.Common.Exceptions;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Feed;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Entities;
using ProLink.Domain.Enums;

namespace ProLink.Application.Services;

public class FeedService : IFeedService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;

    public FeedService(IUnitOfWork unitOfWork, IMapper mapper, INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _notificationService = notificationService;
    }

    public async Task<PaginatedResponse<PostDto>> GetFeedAsync(string userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var connectionIds = await _unitOfWork.Connections.Query()
            .Where(c => c.UserId == userId || c.ConnectedUserId == userId)
            .Select(c => c.UserId == userId ? c.ConnectedUserId : c.UserId)
            .ToListAsync(cancellationToken);
        connectionIds.Add(userId);

        var query = _unitOfWork.Posts.Query()
            .Where(p => connectionIds.Contains(p.AuthorId) && p.Privacy != PostPrivacy.OnlyMe)
            .OrderByDescending(p => p.CreatedAt);

        var total = await query.CountAsync(cancellationToken);
        var posts = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        var dtos = new List<PostDto>();
        foreach (var post in posts)
            dtos.Add(await MapPostAsync(post, cancellationToken));

        return new PaginatedResponse<PostDto>
        {
            Items = dtos,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<PostDto> GetPostAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        var post = await _unitOfWork.Posts.GetByIdAsync(postId, cancellationToken)
            ?? throw new NotFoundException("Post not found.");
        return await MapPostAsync(post, cancellationToken);
    }

    public async Task<PostDto> CreatePostAsync(string userId, CreatePostRequest request, CancellationToken cancellationToken = default)
    {
        var post = new Post
        {
            Id = Guid.NewGuid(),
            AuthorId = userId,
            Content = request.Content,
            PostType = request.PostType,
            Privacy = request.Privacy,
            CompanyId = request.CompanyId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Posts.AddAsync(post, cancellationToken);

        if (request.Media is not null)
        {
            foreach (var media in request.Media)
            {
                await _unitOfWork.PostMedia.AddAsync(new PostMedia
                {
                    Id = Guid.NewGuid(),
                    PostId = post.Id,
                    MediaType = media.MediaType,
                    Url = media.Url,
                    ThumbnailUrl = media.ThumbnailUrl,
                    OrderIndex = media.OrderIndex,
                    CreatedAt = DateTime.UtcNow
                }, cancellationToken);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Fetch connections and notify
        var connections = await _unitOfWork.Connections.ListAsync(
            c => c.UserId == userId || c.ConnectedUserId == userId,
            cancellationToken);
        var connectionUserIds = connections
            .Select(c => c.UserId == userId ? c.ConnectedUserId : c.UserId)
            .Distinct()
            .Where(id => id != userId)
            .ToList();

        string authorName = "A connection";
        if (post.CompanyId.HasValue)
        {
            var company = await _unitOfWork.Companies.GetByIdAsync(post.CompanyId.Value, cancellationToken);
            if (company is not null) authorName = company.Name;
        }
        else
        {
            var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == userId, cancellationToken);
            var profile = profiles.FirstOrDefault();
            if (profile is not null) authorName = $"{profile.FirstName} {profile.LastName}".Trim();
        }

        var contentSnippet = post.Content.Length > 60 ? post.Content.Substring(0, 57) + "..." : post.Content;

        foreach (var connUserId in connectionUserIds)
        {
            await _notificationService.CreateNotificationAsync(
                connUserId,
                NotificationType.CompanyPostPublished,
                "New post published",
                $"{authorName} posted: \"{contentSnippet}\"",
                userId,
                post.Id,
                "Post",
                cancellationToken);
        }

        return await MapPostAsync(post, cancellationToken);
    }

    public async Task<PostDto> SharePostAsync(string userId, SharePostRequest request, CancellationToken cancellationToken = default)
    {
        var original = await _unitOfWork.Posts.GetByIdAsync(request.OriginalPostId, cancellationToken)
            ?? throw new NotFoundException("Original post not found.");

        var share = new Post
        {
            Id = Guid.NewGuid(),
            AuthorId = userId,
            Content = request.Content ?? string.Empty,
            PostType = PostType.Share,
            Privacy = request.Privacy,
            OriginalPostId = original.Id,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Posts.AddAsync(share, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await MapPostAsync(share, cancellationToken);
    }

    public async Task DeletePostAsync(string userId, Guid postId, CancellationToken cancellationToken = default)
    {
        var post = await _unitOfWork.Posts.GetByIdAsync(postId, cancellationToken)
            ?? throw new NotFoundException("Post not found.");
        if (post.AuthorId != userId)
            throw new UnauthorizedException("You cannot delete this post.");

        _unitOfWork.Posts.Remove(post);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<CommentDto> AddCommentAsync(string userId, Guid postId, CreateCommentRequest request, CancellationToken cancellationToken = default)
    {
        _ = await _unitOfWork.Posts.GetByIdAsync(postId, cancellationToken)
            ?? throw new NotFoundException("Post not found.");

        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            PostId = postId,
            AuthorId = userId,
            Content = request.Content,
            ParentCommentId = request.ParentCommentId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Comments.AddAsync(comment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await MapCommentAsync(comment, cancellationToken);
    }

    public async Task<PaginatedResponse<CommentDto>> GetCommentsAsync(Guid postId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Comments.Query()
            .Where(c => c.PostId == postId && c.ParentCommentId == null)
            .OrderByDescending(c => c.CreatedAt);

        var total = await query.CountAsync(cancellationToken);
        var comments = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        var items = new List<CommentDto>();
        foreach (var c in comments)
            items.Add(await MapCommentAsync(c, cancellationToken));

        return new PaginatedResponse<CommentDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<ReactionDto> AddReactionAsync(string userId, Guid postId, ReactionType reactionType, CancellationToken cancellationToken = default)
    {
        var existing = await _unitOfWork.PostReactions.ListAsync(
            r => r.PostId == postId && r.UserId == userId, cancellationToken);
        if (existing.Count > 0)
        {
            var reaction = existing[0];
            reaction.ReactionType = reactionType;
            reaction.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.PostReactions.Update(reaction);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return _mapper.Map<ReactionDto>(reaction);
        }

        var entity = new PostReaction
        {
            Id = Guid.NewGuid(),
            PostId = postId,
            UserId = userId,
            ReactionType = reactionType,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.PostReactions.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<ReactionDto>(entity);
    }

    public async Task RemoveReactionAsync(string userId, Guid postId, CancellationToken cancellationToken = default)
    {
        var reactions = await _unitOfWork.PostReactions.ListAsync(
            r => r.PostId == postId && r.UserId == userId, cancellationToken);
        foreach (var reaction in reactions)
            _unitOfWork.PostReactions.Remove(reaction);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<PostDto> MapPostAsync(Post post, CancellationToken cancellationToken)
    {
        var dto = _mapper.Map<PostDto>(post);
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == post.AuthorId, cancellationToken);
        var profile = profiles.FirstOrDefault();
        if (profile is not null)
        {
            dto.AuthorName = $"{profile.FirstName} {profile.LastName}".Trim();
            dto.AuthorPhotoUrl = profile.ProfilePhotoUrl;
        }

        dto.ReactionCount = await _unitOfWork.PostReactions.Query().CountAsync(r => r.PostId == post.Id, cancellationToken);
        dto.CommentCount = await _unitOfWork.Comments.Query().CountAsync(c => c.PostId == post.Id, cancellationToken);
        var media = await _unitOfWork.PostMedia.ListAsync(m => m.PostId == post.Id, cancellationToken);
        dto.Media = _mapper.Map<IEnumerable<PostMediaDto>>(media);
        return dto;
    }

    private async Task<CommentDto> MapCommentAsync(Comment comment, CancellationToken cancellationToken)
    {
        var dto = _mapper.Map<CommentDto>(comment);
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == comment.AuthorId, cancellationToken);
        var profile = profiles.FirstOrDefault();
        if (profile is not null)
            dto.AuthorName = $"{profile.FirstName} {profile.LastName}".Trim();
        dto.ReplyCount = await _unitOfWork.Comments.Query()
            .CountAsync(c => c.ParentCommentId == comment.Id, cancellationToken);
        return dto;
    }
}
