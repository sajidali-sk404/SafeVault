// Data/IUserRepository.cs
public interface IUserRepository
{
    void AddUser(string username, string email, string passwordHash, string role);

    User? GetUserByUsername(string username);

    User? GetUserByEmail(string email);

    bool UserExists(string username, string email);
}
