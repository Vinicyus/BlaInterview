using BlaInterview.Application.DTOs;
using BlaInterview.Application.Interfaces;
using BlaInterview.Application.Services;
using BlaInterview.Domain.Entities;
using BlaInterview.Domain.Interfaces;
using Moq;

namespace BlaInterview.Application.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repoMock = new();
    private readonly Mock<IPasswordHasher> _hasherMock = new();
    private readonly Mock<IJwtTokenGenerator> _jwtMock = new();
    private readonly UserService _service;

    public UserServiceTests()
    {
        _service = new UserService(_repoMock.Object, _hasherMock.Object, _jwtMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_CreatesUser_WithValidData()
    {
        var dto = new RegisterRequestDto { Username = "johndoe", Email = "john@example.com", Password = "password123" };
        _repoMock.Setup(r => r.ExistsByEmailAsync(It.IsAny<string>())).ReturnsAsync(false);
        _repoMock.Setup(r => r.ExistsByUsernameAsync(It.IsAny<string>())).ReturnsAsync(false);
        _hasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<User>())).ReturnsAsync((User u) => u);

        var result = await _service.RegisterAsync(dto);

        Assert.Equal("johndoe", result.Username);
        Assert.Equal("john@example.com", result.Email);
    }

    [Fact]
    public async Task RegisterAsync_Throws_WhenEmailAlreadyInUse()
    {
        var dto = new RegisterRequestDto { Username = "johndoe", Email = "john@example.com", Password = "password123" };
        _repoMock.Setup(r => r.ExistsByEmailAsync(It.IsAny<string>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.RegisterAsync(dto));
    }

    [Fact]
    public async Task RegisterAsync_Throws_WhenUsernameAlreadyInUse()
    {
        var dto = new RegisterRequestDto { Username = "johndoe", Email = "john@example.com", Password = "password123" };
        _repoMock.Setup(r => r.ExistsByEmailAsync(It.IsAny<string>())).ReturnsAsync(false);
        _repoMock.Setup(r => r.ExistsByUsernameAsync(It.IsAny<string>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.RegisterAsync(dto));
    }

    [Fact]
    public async Task RegisterAsync_Throws_WhenPasswordTooShort()
    {
        var dto = new RegisterRequestDto { Username = "johndoe", Email = "john@example.com", Password = "abc" };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.RegisterAsync(dto));
    }

    [Fact]
    public async Task LoginAsync_ReturnsToken_WithValidCredentials()
    {
        var user = new User { Id = Guid.NewGuid(), Username = "johndoe", Email = "john@example.com", PasswordHash = "hashed", CreatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByEmailAsync("john@example.com")).ReturnsAsync(user);
        _hasherMock.Setup(h => h.Verify("password123", "hashed")).Returns(true);
        _jwtMock.Setup(j => j.GenerateToken(user)).Returns("jwt_token");

        var result = await _service.LoginAsync(new LoginRequestDto { Email = "john@example.com", Password = "password123" });

        Assert.Equal("jwt_token", result.Token);
        Assert.Equal("johndoe", result.User.Username);
    }

    [Fact]
    public async Task LoginAsync_Throws_WhenUserNotFound()
    {
        _repoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _service.LoginAsync(new LoginRequestDto { Email = "x@example.com", Password = "pass" }));
    }

    [Fact]
    public async Task LoginAsync_Throws_WhenPasswordInvalid()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "john@example.com", PasswordHash = "hashed", CreatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByEmailAsync("john@example.com")).ReturnsAsync(user);
        _hasherMock.Setup(h => h.Verify("wrong", "hashed")).Returns(false);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _service.LoginAsync(new LoginRequestDto { Email = "john@example.com", Password = "wrong" }));
    }
}
