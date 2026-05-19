// UserRepository.cs
using MySql.Data.MySqlClient;

public class UserRepository
{
    private readonly string _connStr;
    public UserRepository(string connStr) => _connStr = connStr;

    public void InsertUser(string username, string email)
    {
        const string sql = "INSERT INTO Users (Username, Email) VALUES (@u, @e)";
        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@e", email);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public User GetUserByUsername(string username)
    {
        const string sql = "SELECT UserID, Username, Email FROM Users WHERE Username = @u";
        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", username);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
            return new User
            {
                UserID = reader.GetInt32("UserID"),
                Username = reader.GetString("Username"),
                Email = reader.GetString("Email")
            };
        return null;
    }
}