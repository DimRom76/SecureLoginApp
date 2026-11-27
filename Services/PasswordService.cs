using Microsoft.AspNetCore.Identity;
using SecureLoginApp.Models;

namespace SecureLoginApp.Services;

public class PasswordService
{
    private readonly PasswordHasher<User> _passwordHasher = new();
    private static readonly User DummyUser = new();
    private static readonly string DummyHash = new PasswordHasher<User>()
        .HashPassword(DummyUser, "dummy-password");

    public string HashPassword(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    public bool VerifyPassword(
        User? user,
        string password)
    {
        var result = _passwordHasher.VerifyHashedPassword(
            user ?? DummyUser,
            user?.PasswordHash ?? DummyHash,
            password);
        return user != null && result != PasswordVerificationResult.Failed;
    }
}