using DotNetAuthAPI.Models;

namespace DotNetAuthAPI.Services;

// In-memory store – gerçek projede EF Core + DbContext kullanın
public interface IUserService
{
    User? FindByEmail(string email);
    bool EmailExists(string email);
    bool UsernameExists(string username);
    User Create(string username, string email, string passwordHash, string role = "User");
    IEnumerable<User> GetAll();
}

public class UserService : IUserService
{
    private readonly List<User> _users = [];
    private int _nextId = 1;

    public User? FindByEmail(string email) =>
        _users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public bool EmailExists(string email) => FindByEmail(email) is not null;

    public bool UsernameExists(string username) =>
        _users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

    public User Create(string username, string email, string passwordHash, string role = "User")
    {
        var user = new User
        {
            Id = _nextId++,
            Username = username,
            Email = email,
            PasswordHash = passwordHash,
            Role = role
        };
        _users.Add(user);
        return user;
    }

    public IEnumerable<User> GetAll() => _users.AsReadOnly();
}
