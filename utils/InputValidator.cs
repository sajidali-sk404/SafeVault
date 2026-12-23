// Utils/InputValidator.cs
using System.Net.Mail;
using System.Text.RegularExpressions;

public static class InputValidator
{
    private static readonly Regex UsernamePattern = new(
        @"^[A-Za-z0-9_]{3,30}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant
    );

    private static readonly Regex EmailPattern = new(
        @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?(?:\.[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?)+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant
    );

    public static string SanitizeUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.");

        var trimmed = username.Trim();
        if (!UsernamePattern.IsMatch(trimmed))
            throw new ArgumentException(
                "Username must be 3-30 characters and may only contain letters, numbers, and underscores."
            );

        return trimmed;
    }

    public static string SanitizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.");

        var trimmed = email.Trim();
        if (trimmed.Length > 254 || !EmailPattern.IsMatch(trimmed) || !MailAddress.TryCreate(trimmed, out _))
            throw new ArgumentException("Invalid email format.");

        return trimmed;
    }

    public static string ValidatePassword(string password)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Password cannot be empty.");

        if (password.Length < 8 || password.Length > 128)
            throw new ArgumentException("Password must be between 8 and 128 characters.");

        var hasUpper = password.Any(char.IsUpper);
        var hasLower = password.Any(char.IsLower);
        var hasDigitOrSymbol = password.Any(c => char.IsDigit(c) || !char.IsLetterOrDigit(c));

        if (!hasUpper || !hasLower || !hasDigitOrSymbol)
            throw new ArgumentException(
                "Password must contain uppercase, lowercase, and a number or symbol."
            );

        return password;
    }
}
