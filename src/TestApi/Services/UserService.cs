using TestApi.Models;

namespace TestApi.Services;

public class UserService : IUserService
{
    private readonly List<User> _users = [];
    private int _nextId = 1;

    public IEnumerable<User> GetAll() => _users;

    public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

    public User Create(User user)
    {
        user.Id = _nextId++;
        _users.Add(user);
        return user;
    }

    public User? Update(int id, User user)
    {
        var existing = GetById(id);
        if (existing is null)
            return null;

        existing.Name = user.Name;
        existing.Email = user.Email;
        return existing;
    }

    public bool Delete(int id)
    {
        var user = GetById(id);
        if (user is null)
            return false;

        _users.Remove(user);
        return true;
    }

    public bool EmailExists(string email, int? excludeUserId = null)
    {
        return _users.Any(u =>
            u.Email.Equals(email, StringComparison.Ordinal)
            && u.Id != excludeUserId);
    }
}
