using BlaInterview.Api.Controllers;
using BlaInterview.Application.DTOs;
using BlaInterview.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BlaInterview.Api.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IUserService> _serviceMock = new();
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _controller = new AuthController(_serviceMock.Object);
    }

    [Fact]
    public void Health_ReturnsOk()
    {
        var result = _controller.Health();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Register_ReturnsCreated_WithValidDto()
    {
        var dto = new RegisterRequestDto { Username = "johndoe", Email = "john@example.com", Password = "password123" };
        var user = new UserDto { Id = Guid.NewGuid(), Username = "johndoe", Email = "john@example.com" };
        _serviceMock.Setup(s => s.RegisterAsync(dto)).ReturnsAsync(user);

        var result = await _controller.Register(dto);

        Assert.IsType<CreatedAtActionResult>(result);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_OnArgumentException()
    {
        var dto = new RegisterRequestDto { Username = "", Email = "", Password = "" };
        _serviceMock.Setup(s => s.RegisterAsync(dto)).ThrowsAsync(new ArgumentException("Username is required."));

        var result = await _controller.Register(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Register_ReturnsConflict_WhenEmailInUse()
    {
        var dto = new RegisterRequestDto { Username = "johndoe", Email = "john@example.com", Password = "password123" };
        _serviceMock.Setup(s => s.RegisterAsync(dto)).ThrowsAsync(new InvalidOperationException("Email is already in use."));

        var result = await _controller.Register(dto);

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task Login_ReturnsOk_WithValidCredentials()
    {
        var dto = new LoginRequestDto { Email = "john@example.com", Password = "password123" };
        var response = new LoginResponseDto { Token = "jwt_token", User = new UserDto { Username = "johndoe" } };
        _serviceMock.Setup(s => s.LoginAsync(dto)).ReturnsAsync(response);

        var result = await _controller.Login(dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(response, ok.Value);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WithInvalidCredentials()
    {
        var dto = new LoginRequestDto { Email = "john@example.com", Password = "wrong" };
        _serviceMock.Setup(s => s.LoginAsync(dto)).ThrowsAsync(new UnauthorizedAccessException("Invalid credentials."));

        var result = await _controller.Login(dto);

        Assert.IsType<UnauthorizedObjectResult>(result);
    }
}
