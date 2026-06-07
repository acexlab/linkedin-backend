using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using AutoMapper;
using ProLink.Application.Interfaces.Persistence;
using ProLink.API.Controllers;
using ProLink.Application.DTOs.User;
using ProLink.Application.DTOs.Common;
using ProLink.Application.Services.Interfaces;
using Xunit;
using FluentAssertions;

namespace ProLink.Tests;

public class ProfileControllerTests
{
    private readonly Mock<IProfileService> _mockProfileService;
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IMapper> _mockMapper;
    private readonly ProfileController _controller;

    public ProfileControllerTests()
    {
        _mockProfileService = new Mock<IProfileService>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockMapper = new Mock<IMapper>();
        _controller = new ProfileController(_mockProfileService.Object, _mockUnitOfWork.Object, _mockMapper.Object);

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
    public async Task GetProfile_ReturnsOk_WithUserProfile()
    {
        // Arrange
        var userId = "user-123";
        var expectedProfile = new UserProfileDto { UserId = userId, FirstName = "John", LastName = "Doe" };
        _mockProfileService.Setup(s => s.GetProfileAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedProfile);

        // Act
        var result = await _controller.GetProfile(userId, CancellationToken.None);

        // Assert
        var actionResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = actionResult.Value.Should().BeOfType<ApiResponse<UserProfileDto>>().Subject;
        apiResponse.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(expectedProfile);
    }

    [Fact]
    public async Task GetMyProfile_ReturnsOk_WithCurrentUserProfile()
    {
        // Arrange
        var expectedProfile = new UserProfileDto { UserId = "user-123", FirstName = "John", LastName = "Doe" };
        _mockProfileService.Setup(s => s.GetProfileAsync("user-123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedProfile);

        // Act
        var result = await _controller.GetMyProfile(CancellationToken.None);

        // Assert
        var actionResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = actionResult.Value.Should().BeOfType<ApiResponse<UserProfileDto>>().Subject;
        apiResponse.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(expectedProfile);
    }

    [Fact]
    public async Task UpdateProfile_ReturnsOk_WithUpdatedProfile()
    {
        // Arrange
        var request = new UpdateProfileRequest { FirstName = "Updated", LastName = "Name" };
        var expectedProfile = new UserProfileDto { UserId = "user-123", FirstName = "Updated", LastName = "Name" };
        _mockProfileService.Setup(s => s.UpdateProfileAsync("user-123", request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedProfile);

        // Act
        var result = await _controller.UpdateProfile(request, CancellationToken.None);

        // Assert
        var actionResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = actionResult.Value.Should().BeOfType<ApiResponse<UserProfileDto>>().Subject;
        apiResponse.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(expectedProfile);
    }

    [Fact]
    public async Task AddExperience_ReturnsOk_WithAddedExperience()
    {
        // Arrange
        var request = new AddExperienceRequest { Company = "Google", Title = "Software Engineer" };
        var expectedExperience = new ExperienceDto { Id = Guid.NewGuid(), Company = "Google", Title = "Software Engineer" };
        _mockProfileService.Setup(s => s.AddExperienceAsync("user-123", request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedExperience);

        // Act
        var result = await _controller.AddExperience(request, CancellationToken.None);

        // Assert
        var actionResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = actionResult.Value.Should().BeOfType<ApiResponse<ExperienceDto>>().Subject;
        apiResponse.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(expectedExperience);
    }
}
