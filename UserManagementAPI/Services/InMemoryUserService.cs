using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public class InMemoryUserService : IUserService
{
    private readonly List<User> users = [];
    private readonly object syncRoot = new();
    private int nextId = 1;

    public IReadOnlyCollection<User> GetAll()
    {
        lock (syncRoot)
        {
            return users
                .Select(Clone)
                .ToArray();
        }
    }

    public User? GetById(int id)
    {
        lock (syncRoot)
        {
            var user = users.FirstOrDefault(user => user.Id == id);

            return user is null ? null : Clone(user);
        }
    }

    public User Create(User user)
    {
        lock (syncRoot)
        {
            var createdUser = new User
            {
                Id = nextId++,
                Name = user.Name,
                Email = user.Email
            };

            users.Add(createdUser);

            return Clone(createdUser);
        }
    }

    public User? Update(int id, User user)
    {
        lock (syncRoot)
        {
            var existingUser = users.FirstOrDefault(user => user.Id == id);

            if (existingUser is null)
            {
                return null;
            }

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;

            return Clone(existingUser);
        }
    }

    public bool Delete(int id)
    {
        lock (syncRoot)
        {
            var user = users.FirstOrDefault(user => user.Id == id);

            if (user is null)
            {
                return false;
            }

            users.Remove(user);

            return true;
        }
    }

    private static User Clone(User user)
    {
        return new User
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        };
    }
}