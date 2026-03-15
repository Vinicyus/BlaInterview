using BlaInterview.Infrastructure.Security;

namespace BlaInterview.Infrastructure.Tests.Security;

public class BcryptPasswordHasherTests
{
    private readonly BcryptPasswordHasher _hasher = new();

    [Fact]
    public void Hash_ReturnsNonEmptyString()
    {
        var hash = _hasher.Hash("password123");

        Assert.False(string.IsNullOrEmpty(hash));
        Assert.NotEqual("password123", hash);
    }

    [Fact]
    public void Verify_ReturnsTrue_WithCorrectPassword()
    {
        var hash = _hasher.Hash("mypassword");

        Assert.True(_hasher.Verify("mypassword", hash));
    }

    [Fact]
    public void Verify_ReturnsFalse_WithWrongPassword()
    {
        var hash = _hasher.Hash("mypassword");

        Assert.False(_hasher.Verify("wrongpassword", hash));
    }

    [Fact]
    public void Hash_ProducesDifferentHashesForSameInput()
    {
        var hash1 = _hasher.Hash("password");
        var hash2 = _hasher.Hash("password");

        Assert.NotEqual(hash1, hash2);
    }
}
