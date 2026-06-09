using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProLink.Application.Common.Exceptions;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Feed;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Entities;
using ProLink.Domain.Enums;
using System.Security.Claims;

namespace ProLink.API.Controllers;

[Authorize]
[Route("api/posts")]
[ApiController]
public class PostsController : ApiControllerBase
{
    private readonly IFeedService _feedService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PostsController(IFeedService feedService, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _feedService = feedService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    [HttpGet("feed")]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<PostDto>>>> GetFeed([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _feedService.GetFeedAsync(UserId, page, pageSize, cancellationToken);
        return OkResponse(result, "Feed retrieved successfully.");
    }

    [HttpGet("{postId}")]
    public async Task<ActionResult<ApiResponse<PostDto>>> GetPost(Guid postId, CancellationToken cancellationToken)
    {
        var result = await _feedService.GetPostAsync(postId, cancellationToken);
        return OkResponse(result, "Post retrieved successfully.");
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<PostDto>>> CreatePost([FromBody] CreatePostRequest request, CancellationToken cancellationToken)
    {
        var result = await _feedService.CreatePostAsync(UserId, request, cancellationToken);
        return CreatedResponse(nameof(GetPost), new { postId = result.Id }, result, "Post created successfully.");
    }

    [HttpPut("{postId}")]
    public async Task<ActionResult<ApiResponse<PostDto>>> EditPost(Guid postId, [FromBody] UpdatePostRequest request, CancellationToken cancellationToken)
    {
        var post = await _unitOfWork.Posts.GetByIdAsync(postId, cancellationToken)
            ?? throw new NotFoundException("Post not found.");

        if (post.AuthorId != UserId)
            throw new UnauthorizedException("You cannot edit this post.");

        post.Content = request.Content;
        post.Privacy = request.Privacy;
        post.IsEdited = true;
        post.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Posts.Update(post);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = await _feedService.GetPostAsync(postId, cancellationToken);
        return OkResponse(dto, "Post updated successfully.");
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<PostDto>>>> GetUserPosts(string userId, CancellationToken cancellationToken)
    {
        var posts = await _unitOfWork.Posts.Query()
            .Where(p => p.AuthorId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        var dtos = new List<PostDto>();
        foreach (var post in posts)
        {
            dtos.Add(await _feedService.GetPostAsync(post.Id, cancellationToken));
        }

        return OkResponse<IEnumerable<PostDto>>(dtos, "User posts retrieved successfully.");
    }

    [HttpPost("share")]
    public async Task<ActionResult<ApiResponse<PostDto>>> SharePost([FromBody] SharePostRequest request, CancellationToken cancellationToken)
    {
        var result = await _feedService.SharePostAsync(UserId, request, cancellationToken);
        return CreatedResponse(nameof(GetPost), new { postId = result.Id }, result, "Post shared successfully.");
    }

    [HttpDelete("{postId}")]
    public async Task<ActionResult<ApiResponse<object>>> DeletePost(Guid postId, CancellationToken cancellationToken)
    {
        await _feedService.DeletePostAsync(UserId, postId, cancellationToken);
        return OkResponse<object>(null, "Post deleted successfully.");
    }

    [HttpPost("{postId}/comment")]
    public async Task<ActionResult<ApiResponse<CommentDto>>> AddComment(Guid postId, [FromBody] CreateCommentRequest request, CancellationToken cancellationToken)
    {
        var result = await _feedService.AddCommentAsync(UserId, postId, request, cancellationToken);
        return OkResponse(result, "Comment added successfully.");
    }

    [HttpGet("{postId}/comments")]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<CommentDto>>>> GetComments(Guid postId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _feedService.GetCommentsAsync(postId, page, pageSize, cancellationToken);
        return OkResponse(result, "Comments retrieved successfully.");
    }

    [HttpPost("{postId}/react")]
    public async Task<ActionResult<ApiResponse<ReactionDto>>> AddReaction(Guid postId, [FromBody] AddReactionRequest request, CancellationToken cancellationToken)
    {
        var result = await _feedService.AddReactionAsync(UserId, postId, request.ReactionType, cancellationToken);
        return OkResponse(result, "Reaction added successfully.");
    }

    [HttpDelete("{postId}/react")]
    public async Task<ActionResult<ApiResponse<object>>> RemoveReaction(Guid postId, CancellationToken cancellationToken)
    {
        await _feedService.RemoveReactionAsync(UserId, postId, cancellationToken);
        return OkResponse<object>(null, "Reaction removed successfully.");
    }

    [HttpPost("{postId}/like")]
    public async Task<ActionResult<ApiResponse<ReactionDto>>> LikePost(Guid postId, CancellationToken cancellationToken)
    {
        var result = await _feedService.AddReactionAsync(UserId, postId, ReactionType.Like, cancellationToken);
        return OkResponse(result, "Post liked successfully.");
    }

    [HttpDelete("{postId}/like")]
    public async Task<ActionResult<ApiResponse<object>>> UnlikePost(Guid postId, CancellationToken cancellationToken)
    {
        await _feedService.RemoveReactionAsync(UserId, postId, cancellationToken);
        return OkResponse<object>(null, "Post unliked successfully.");
    }

    [HttpPut("comments/{commentId}")]
    [HttpPut("/api/comments/{commentId}")]
    public async Task<ActionResult<ApiResponse<CommentDto>>> EditComment(Guid commentId, [FromBody] EditCommentRequest request, CancellationToken cancellationToken)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(commentId, cancellationToken)
            ?? throw new NotFoundException("Comment not found.");

        if (comment.AuthorId != UserId)
            throw new UnauthorizedException("You cannot edit this comment.");

        comment.Content = request.Content;
        comment.IsEdited = true;
        comment.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Comments.Update(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<CommentDto>(comment);
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == comment.AuthorId, cancellationToken);
        var profile = profiles.FirstOrDefault();
        if (profile is not null)
            dto.AuthorName = $"{profile.FirstName} {profile.LastName}".Trim();

        return OkResponse(dto, "Comment updated successfully.");
    }

    [HttpDelete("comments/{commentId}")]
    [HttpDelete("/api/comments/{commentId}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteComment(Guid commentId, CancellationToken cancellationToken)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(commentId, cancellationToken)
            ?? throw new NotFoundException("Comment not found.");

        if (comment.AuthorId != UserId)
            throw new UnauthorizedException("You cannot delete this comment.");

        _unitOfWork.Comments.Remove(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OkResponse<object>(null, "Comment deleted successfully.");
    }

    [HttpPost("{postId}/repost")]
    public async Task<ActionResult<ApiResponse<PostDto>>> RepostPost(Guid postId, [FromBody] RepostRequest? request, CancellationToken cancellationToken)
    {
        var shareRequest = new SharePostRequest
        {
            OriginalPostId = postId,
            Content = request?.Content ?? string.Empty,
            Privacy = request?.Privacy ?? PostPrivacy.Public
        };
        var result = await _feedService.SharePostAsync(UserId, shareRequest, cancellationToken);
        return OkResponse(result, "Post reposted successfully.");
    }

    [HttpDelete("{postId}/repost")]
    public async Task<ActionResult<ApiResponse<object>>> RemoveRepost(Guid postId, CancellationToken cancellationToken)
    {
        var reposts = await _unitOfWork.Posts.ListAsync(
            p => p.AuthorId == UserId && p.OriginalPostId == postId && p.PostType == PostType.Share,
            cancellationToken);

        var repost = reposts.FirstOrDefault()
            ?? throw new NotFoundException("Repost not found.");

        _unitOfWork.Posts.Remove(repost);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OkResponse<object>(null, "Repost removed successfully.");
    }

    [HttpPost("{postId}/save")]
    public async Task<ActionResult<ApiResponse<object>>> SavePost(Guid postId, CancellationToken cancellationToken)
    {
        var post = await _unitOfWork.Posts.GetByIdAsync(postId, cancellationToken)
            ?? throw new NotFoundException("Post not found.");

        var existingSave = await _unitOfWork.SavedPosts.ListAsync(
            sp => sp.UserId == UserId && sp.PostId == postId,
            cancellationToken);

        if (existingSave.Any())
            throw new ConflictException("Post is already saved.");

        var savedPost = new SavedPost
        {
            Id = Guid.NewGuid(),
            UserId = UserId,
            PostId = postId,
            SavedAt = DateTime.UtcNow
        };

        await _unitOfWork.SavedPosts.AddAsync(savedPost, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OkResponse<object>(null, "Post saved successfully.");
    }

    [HttpDelete("{postId}/save")]
    public async Task<ActionResult<ApiResponse<object>>> UnsavePost(Guid postId, CancellationToken cancellationToken)
    {
        var existingSave = await _unitOfWork.SavedPosts.ListAsync(
            sp => sp.UserId == UserId && sp.PostId == postId,
            cancellationToken);

        var saved = existingSave.FirstOrDefault()
            ?? throw new NotFoundException("Saved post not found.");

        _unitOfWork.SavedPosts.Remove(saved);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OkResponse<object>(null, "Post unsaved successfully.");
    }
}

public class UpdatePostRequest
{
    public string Content { get; set; } = string.Empty;
    public PostPrivacy Privacy { get; set; } = PostPrivacy.Public;
}

public class EditCommentRequest
{
    public string Content { get; set; } = string.Empty;
}

public class RepostRequest
{
    public string? Content { get; set; }
    public PostPrivacy Privacy { get; set; } = PostPrivacy.Public;
}
