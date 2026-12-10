using StrongHub.Data;
using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// Handles the login with username and password.
/// Looks for the username among members, trainers and administrators.
/// </summary>
public class AuthController
{
    private readonly IRepository<BasicUser> _users;
    private readonly IRepository<Trainer> _trainers;
    private readonly IRepository<Admin> _admins;
    private readonly Session _session;

    /// <summary>Creates the controller with the data it needs.</summary>
    public AuthController(IRepository<BasicUser> users, IRepository<Trainer> trainers, IRepository<Admin> admins, Session session)
    {
        _users = users;
        _trainers = trainers;
        _admins = admins;
        _session = session;
    }

    /// <summary>
    /// Logs in. Upper/lower case of the username is ignored.
    /// Throws ValidationException if a field is empty, the data is wrong or the account is deactivated.
    /// The same message is used for a wrong username and a wrong password, so nobody can guess which usernames exist.
    /// </summary>
    public void Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            throw new ValidationException("Type your username and your password.");
        }

        User user = FindUser(username.Trim());
        if (user == null || !PasswordHasher.Verify(password, user.Password))
        {
            throw new ValidationException("The username or the password is not correct.");
        }
        if (!user.IsActive)
        {
            throw new ValidationException("This account is deactivated. Contact the administrator.");
        }
        _session.CurrentUser = user;
    }

    /// <summary>Looks for the username in the three user tables. Returns null if it is not found.</summary>
    private User FindUser(string username)
    {
        User member = _users.GetAll().FirstOrDefault(u => SameName(u, username));
        if (member != null)
        {
            return member;
        }
        User trainer = _trainers.GetAll().FirstOrDefault(t => SameName(t, username));
        if (trainer != null)
        {
            return trainer;
        }
        return _admins.GetAll().FirstOrDefault(a => SameName(a, username));
    }

    /// <summary>True if the user has that username (upper/lower case ignored).</summary>
    private static bool SameName(User user, string username)
    {
        return string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase);
    }
}
