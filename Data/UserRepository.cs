// Data/UserRepository.cs
using MySql.Data.MySqlClient;

public class UserRepository
{
    private readonly string _connectionString;

    public UserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void AddUser(string username, string email, string passwordHash, string role)
    {
        using (var connection = new MySqlConnection(_connectionString))
        {
            connection.Open();
            string query =
                "INSERT INTO Users (Username, Email, PasswordHash, Role) VALUES (@Username, @Email, @PasswordHash, @Role)";
            using (var cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public User GetUserByUsername(string username)
    {
        using (var connection = new MySqlConnection(_connectionString))
        {
            connection.Open();
            string query =
                "SELECT UserID, Username, Email, PasswordHash, Role FROM Users WHERE Username = @Username";
            using (var cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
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
            }
        }
        return null;
    }

    internal void AddUser(string safeUsername, string safeEmail)
    {
        throw new NotImplementedException();
    }
}
