// AuthService.cs
using BCrypt.Net;
using System.Collections.Generic;

public class AuthService
{
    private static readonly Dictionary<string, User> _users = new();

    public bool Register(string username, string password, string role = "user")
    {
        if (_users.ContainsKey(username)) return false;
        _users[username] = new User
        {
            Username = username,
            PasswordHash = BCrypt.HashPassword(password),
            Role = role
        };
        return true;
    }

    public User Login(string username, string password)
    {
        if (!_users.TryGetValue(username, out var user)) return null;
        return BCrypt.Verify(password, user.PasswordHash) ? user : null;
    }
}

public class User
{
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    public string Role { get; set; }
}