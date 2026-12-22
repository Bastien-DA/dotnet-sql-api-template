using Infrastructure.Users;
using System.Buffers.Binary;

namespace Infrastructure.Tests;

public class Pbkdf2PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public void Hash_is_verified_with_the_right_password_only()
    {
        string hash = _hasher.Hash("correct horse battery staple");

        Assert.DoesNotContain("correct horse", hash);
        Assert.True(_hasher.Verify(hash, "correct horse battery staple"));
        Assert.False(_hasher.Verify(hash, "wrong password"));
    }

    [Fact]
    public void Verify_rejects_the_empty_hash_left_by_the_migration()
    {
        Assert.False(_hasher.Verify("", "any password"));
    }

    [Fact]
    public void Hash_is_salted()
    {
        Assert.NotEqual(_hasher.Hash("same password"), _hasher.Hash("same password"));
    }
    
    [Fact]
    public void Hash_uses_HMAC_SHA512_with_the_OWASP_iteration_count()
    {
        byte[] bytes = Convert.FromBase64String(_hasher.Hash("any password"));

        Assert.Equal(0x01, bytes[0]);
        Assert.Equal(2u, BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(1))); // KeyDerivationPrf.HMACSHA512
        Assert.Equal((uint)Pbkdf2PasswordHasher.IterationCount, BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(5)));
    }
}