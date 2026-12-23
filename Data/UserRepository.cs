// Data/UserRepository.cs
using MySql.Data.MySqlClient;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Connection string cannot be empty.", nameof(connectionString));

        _connectionString = connectionString;
    }

    public void EnsureSchema()
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string query =
            """
            CREATE TABLE IF NOT EXISTS Users (
                UserID INT AUTO_INCREMENT PRIMARY KEY,
                Username VARCHAR(30) NOT NULL UNIQUE,
                Email VARCHAR(254) NOT NULL UNIQUE,
                PasswordHash VARCHAR(255) NOT NULL,
                Role VARCHAR(20) NOT NULL DEFAULT 'user',
                CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
            );
            """;

        using var cmd = new MySqlCommand(query, connection);
        cmd.ExecuteNonQuery();
    }

    public void AddUser(string username, string email, string passwordHash, string role)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string query =
            "INSERT INTO Users (Username, Email, PasswordHash, Role) VALUES (@Username, @Email, @PasswordHash, @Role);";

        using var cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@Username", username);
        cmd.Parameters.AddWithValue("@Email", email);
        cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
        cmd.Parameters.AddWithValue("@Role", role);

        try
        {
            cmd.ExecuteNonQuery();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new InvalidOperationException("Username or email is already registered.", ex);
        }
    }

    public User? GetUserByUsername(string username)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string query =
            "SELECT UserID, Username, Email, PasswordHash, Role FROM Users WHERE Username = @Username;";

        using var cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@Username", username);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapUser(reader) : null;
    }

    public User? GetUserByEmail(string email)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string query =
            "SELECT UserID, Username, Email, PasswordHash, Role FROM Users WHERE Email = @Email;";

        using var cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@Email", email);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapUser(reader) : null;
    }

    public bool UserExists(string username, string email)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string query =
            "SELECT COUNT(*) FROM Users WHERE Username = @Username OR Email = @Email;";

        using var cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@Username", username);
        cmd.Parameters.AddWithValue("@Email", email);

        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    private static User MapUser(MySqlDataReader reader)
    {
        return new User
        {
            UserID = reader.GetInt32("UserID"),
            Username = reader.GetString("Username"),
            Email = reader.GetString("Email"),
            PasswordHash = reader.GetString("PasswordHash"),
            Role = reader.GetString("Role"),
        };
    }
}
