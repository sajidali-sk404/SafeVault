// Data/InMemoryUserRepository.cs
using System.Collections.Concurrent;

public class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<string, User> _users = new(StringComparer.OrdinalIgnoreCase);
    private int _nextId;

    public void AddUser(string username, string email, string passwordHash, string role)
    {
        if (UserExists(username, email))
            throw new InvalidOperationException("Username or email is already registered.");

        var id = Interlocked.Increment(ref _nextId);
        var user = new User
        {
            UserID = id,
            Username = username,
            Email = email,
            PasswordHash = passwordHash,
            Role = role,
        };

        if (!_users.TryAdd(username, user))
            throw new InvalidOperationException("Username is already registered.");
    }

    public User? GetUserByUsername(string username)
    {
        return _users.TryGetValue(username, out var user) ? user : null;
    }

    public User? GetUserByEmail(string email)
    {
        return _users.Values.FirstOrDefault(u =>
            string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));
    }

    public bool UserExists(string username, string email)
    {
        return _users.ContainsKey(username)
            || _users.Values.Any(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));
    }
}
