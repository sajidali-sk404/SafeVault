// Services/AuthService.cs
using BCrypt.Net;

public class AuthService
{
    private static readonly string DummyHash = BCrypt.Net.BCrypt.HashPassword(
        "SafeVault-dummy-password-1!",
        workFactor: 12
    );

    private readonly IUserRepository _userRepository;

    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public bool Register(string username, string email, string password, string role = "user")
    {
        CreateUser(username, email, password, role);
        return true;
    }

    public User CreateUser(string username, string email, string password, string role = "user")
    {
        var safeUsername = InputValidator.SanitizeUsername(username);
        var safeEmail = InputValidator.SanitizeEmail(email);
        InputValidator.ValidatePassword(password);

        var normalizedRole = (role ?? "user").Trim().ToLowerInvariant();
        if (normalizedRole is not ("user" or "admin"))
            throw new ArgumentException("Invalid role.");

        if (_userRepository.UserExists(safeUsername, safeEmail))
            throw new InvalidOperationException("Username or email is already registered.");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
        _userRepository.AddUser(safeUsername, safeEmail, passwordHash, normalizedRole);

        return new User
        {
            Username = safeUsername,
            Email = safeEmail,
            Role = normalizedRole,
        };
    }

    public User? Authenticate(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            return null;

        string safeUsername;
        try
        {
            safeUsername = InputValidator.SanitizeUsername(username);
        }
        catch (ArgumentException)
        {
            return null;
        }

        var user = _userRepository.GetUserByUsername(safeUsername);
        if (string.IsNullOrEmpty(user?.PasswordHash))
        {
            // Keep the response time similar for unknown users.
            BCrypt.Net.BCrypt.Verify(password, DummyHash);
            return null;
        }

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) ? user : null;
        }
        catch (SaltParseException)
        {
            return null;
        }
    }

    public bool Login(string username, string password)
    {
        return Authenticate(username, password) != null;
    }
}
