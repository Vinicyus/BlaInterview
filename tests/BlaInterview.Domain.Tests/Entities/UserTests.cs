using BlaInterview.Domain.Entities;

namespace BlaInterview.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void User_CanSetAllProperties()
    {
        var id = Guid.NewGuid();
        var now = DateTime.UtcNow;

        var user = new User
        {
            Id = id,
            Username = "johndoe",
            Email = "john@example.com",
            PasswordHash = "hashed_password",
            CreatedAt = now
        };

        Assert.Equal(id, user.Id);
        Assert.Equal("johndoe", user.Username);
        Assert.Equal("john@example.com", user.Email);
        Assert.Equal("hashed_password", user.PasswordHash);
        Assert.Equal(now, user.CreatedAt);
    }
}
