using Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Infrastructure.Users;

public class Pbkdf2PasswordHasher : IPasswordHasher
{
    public const int IterationCount = 220_000;

    private readonly PasswordHasher<User> _hasher =
        new(Options.Create(new PasswordHasherOptions { IterationCount = IterationCount }));

    public string Hash(string password) => _hasher.HashPassword(null!, password);
    
    public bool Verify(string hash, string password) =>
        _hasher.VerifyHashedPassword(null!, hash, password) != PasswordVerificationResult.Failed;
}