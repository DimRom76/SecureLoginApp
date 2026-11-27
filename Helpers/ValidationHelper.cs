using System.Text.RegularExpressions;

namespace SecureLoginApp.Helpers;

public static class ValidationHelpers
{
    public static bool IsValidInput(
        string input,
        string allowedSpecialCharacters = "")
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        var validCharacters = allowedSpecialCharacters.ToHashSet();

        return input.All(c =>
            char.IsLetterOrDigit(c) ||
            validCharacters.Contains(c));
    }

    public static bool IsValidXssInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return true;

        string lowerInput = input.ToLowerInvariant();

        string[] dangerousPatterns =
        {
            "<script",
            "</script>",
            "<iframe",
            "</iframe>",
            "javascript:",
            "onerror=",
            "onload=",
            "onclick="
        };

        return !dangerousPatterns.Any(lowerInput.Contains);
    }

    public static bool IsValidUsername(string username)
    {
        return IsValidInput(username);
    }

    public static bool IsValidPassword(string password)
    {
        const string allowedSpecialCharacters = "!@#$%^&*?";

        return IsValidInput(
            password,
            allowedSpecialCharacters) && password.Length >= 4;
    }
}
