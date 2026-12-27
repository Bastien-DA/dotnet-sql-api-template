using Domain.Users;
using Infrastructure.Users;
using Infrastructure.Users.Entity;

namespace Infrastructure.Tests;

public class UserMappingExtensionsTests
{
    [Fact]
    public void ToEntity_truncates_CreatedAt_to_the_microsecond_precision_supported_by_PostgreSQL()
    {
        User user = User.Create("ada@example.com", "Ada", "Lovelace", "hash");

        UserEntity entity = user.ToEntity();

        Assert.Equal(0, entity.CreatedAt.Ticks % 10);
        Assert.True(user.CreatedAt - entity.CreatedAt < TimeSpan.FromTicks(10));
        Assert.Equal(user.CreatedAt.Kind, entity.CreatedAt.Kind);
    }

    [Fact]
    public void ToEntity_then_ToModel_returns_a_stable_CreatedAt()
    {
        UserEntity entity = User.Create("ada@example.com", "Ada", "Lovelace", "hash").ToEntity();

        Assert.Equal(entity.CreatedAt, entity.ToModel().CreatedAt);
    }

    [Fact]
    public void PasswordHash_survives_ToEntity_then_ToModel()
    {
        UserEntity entity = User.Create("ada@example.com", "Ada", "Lovelace", "hash").ToEntity();

        Assert.Equal("hash", entity.PasswordHash);
        Assert.Equal("hash", entity.ToModel().PasswordHash);
    }
}
