using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using AutoMapper;
using ProLink.Application.Interfaces.Persistence;
using ProLink.API.Controllers;
using ProLink.Application.DTOs.Feed;
using ProLink.Application.DTOs.Common;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Enums;
using Xunit;
using FluentAssertions;

namespace ProLink.Tests;

public class PostsControllerTests
{
    private readonly Mock<IFeedService> _mockFeedService;
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IMapper> _mockMapper;
    private readonly PostsController _controller;

    public PostsControllerTests()
    {
        _mockFeedService = new Mock<IFeedService>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockMapper = new Mock<IMapper>();
        _controller = new PostsController(_mockFeedService.Object, _mockUnitOfWork.Object, _mockMapper.Object);

        // Setup HttpContext with dummy user details
        var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "user-123")
        }, "TestAuth"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };
    }

    [Fact]
    public async Task GetFeed_ReturnsOk_WithFeedItems()
    {
        // Arrange
        var feedItems = new List<PostDto>
        {
            new PostDto { Id = Guid.NewGuid(), Content = "Hello Word" }
        };
        var expectedResponse = new PaginatedResponse<PostDto>
        {
            Items = feedItems,
            Page = 1,
            PageSize = 10,
            TotalCount = 1
        };
        
        _mockFeedService.Setup(s => s.GetFeedAsync("user-123", 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.GetFeed(1, 10, CancellationToken.None);

        // Assert
        var actionResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = actionResult.Value.Should().BeOfType<ApiResponse<PaginatedResponse<PostDto>>>().Subject;
        apiResponse.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(expectedResponse);
    }

    [Fact]
    public async Task GetPost_ReturnsOk_WithPostDetails()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var expectedPost = new PostDto { Id = postId, Content = "A specific post" };

        _mockFeedService.Setup(s => s.GetPostAsync(postId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedPost);

        // Act
        var result = await _controller.GetPost(postId, CancellationToken.None);

        // Assert
        var actionResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = actionResult.Value.Should().BeOfType<ApiResponse<PostDto>>().Subject;
        apiResponse.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(expectedPost);
    }

    [Fact]
    public async Task CreatePost_ReturnsCreated_WithPostDetails()
    {
        // Arrange
        var request = new CreatePostRequest { Content = "New Post content", PostType = PostType.Text };
        var expectedPost = new PostDto { Id = Guid.NewGuid(), Content = "New Post content" };

        _mockFeedService.Setup(s => s.CreatePostAsync("user-123", request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedPost);

        // Act
        var result = await _controller.CreatePost(request, CancellationToken.None);

        // Assert
        var actionResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var apiResponse = actionResult.Value.Should().BeOfType<ApiResponse<PostDto>>().Subject;
        apiResponse.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(expectedPost);
    }

    [Fact]
    public async Task AddComment_ReturnsOk_WithCommentDetails()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var request = new CreateCommentRequest { Content = "Nice post!" };
        var expectedComment = new CommentDto { Id = Guid.NewGuid(), Content = "Nice post!", AuthorName = "Test User" };

        _mockFeedService.Setup(s => s.AddCommentAsync("user-123", postId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedComment);

        // Act
        var result = await _controller.AddComment(postId, request, CancellationToken.None);

        // Assert
        var actionResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = actionResult.Value.Should().BeOfType<ApiResponse<CommentDto>>().Subject;
        apiResponse.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(expectedComment);
    }
}
