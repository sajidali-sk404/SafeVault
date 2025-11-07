// Utils/InputValidator.cs
using System.Text.RegularExpressions;
using System.Web;

public static class InputValidator
{
    public static string SanitizeUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.");

        // Allow only letters, numbers, underscores
        var sanitized = Regex.Replace(username, @"[^\w]", "");
        return sanitized;
    }

    public static string SanitizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.");

        // Basic email pattern check
        var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if (!Regex.IsMatch(email, emailPattern))
            throw new ArgumentException("Invalid email format.");

        // Encode to prevent XSS
        return HttpUtility.HtmlEncode(email);
    }
}
