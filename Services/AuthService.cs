// Services/AuthService.cs
using BCrypt.Net;

public class AuthService
{
    private readonly UserRepository _userRepository;

    public AuthService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public bool Register(string username, string email, string password, string role = "user")
    {
        string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
        _userRepository.AddUser(username, email, passwordHash, role);
        return true;
    }

    public bool Login(string username, string password)
    {
        var user = _userRepository.GetUserByUsername(username);
        if (user == null)
            return false;

        return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
    }
}
