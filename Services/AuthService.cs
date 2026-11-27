using Microsoft.EntityFrameworkCore;
using SecureLoginApp.Data;
using SecureLoginApp.Helpers;
using SecureLoginApp.Services;
using SecureLoginApp.Models;

namespace SecureLoginApp.Services;

public enum RegistrationResult
{
    InvalidInput,
    AlreadyExists,
    Created
}

public class AuthService
{
    private readonly ApplicationDbContext _context;
    private readonly PasswordService _passwordService;

    public AuthService(ApplicationDbContext context, PasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }
    public RegistrationResult RegisterUser(
        string username,
        string email,
        string password)
    {
        if (!ValidationHelpers.IsValidUsername(username))
            return RegistrationResult.InvalidInput;

        if (!ValidationHelpers.IsValidXssInput(username))
            return RegistrationResult.InvalidInput;

        if (!ValidationHelpers.IsValidXssInput(email))
            return RegistrationResult.InvalidInput;

        if (!ValidationHelpers.IsValidPassword(password))
            return RegistrationResult.InvalidInput;

        var user = new User
        {
            Username = username,
            Email = email,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _passwordService.HashPassword(user, password);

        bool userExists =
            _context.Users.Any(u =>
                u.Username == username);

        if (userExists)
            return RegistrationResult.AlreadyExists;

        _context.Users.Add(user);
        _context.SaveChanges();

        return RegistrationResult.Created;
    }    

    public bool LoginUser(string username, string password)
    {
        if (!ValidationHelpers.IsValidUsername(username))
            return false;

        if (string.IsNullOrWhiteSpace(password))
            return false;

        if (!ValidationHelpers.IsValidXssInput(username))
            return false;

        var user = _context.Users
            .FirstOrDefault(u =>
                u.Username == username &&
                u.IsActive);

        return _passwordService.VerifyPassword(user, password);
    }
}