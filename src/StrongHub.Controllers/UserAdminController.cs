using StrongHub.Data;
using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// User maintenance for the administrator: reset a password and activate or deactivate a user.
/// </summary>
public class UserAdminController
{
    private readonly IRepository<BasicUser> _users;
    private readonly IRepository<Trainer> _trainers;
    private readonly Session _session;

    /// <summary>Creates the controller with the data it needs.</summary>
    public UserAdminController(IRepository<BasicUser> users, IRepository<Trainer> trainers, Session session)
    {
        _users = users;
        _trainers = trainers;
        _session = session;
    }

    /// <summary>Returns all members and trainers as table rows. Administrator only.</summary>
    public List<UserRow> GetUsers()
    {
        CheckAdmin();
        List<UserRow> rows = new List<UserRow>();
        foreach (BasicUser u in _users.GetAll())
        {
            rows.Add(CreateRow(u, "Member"));
        }
        foreach (Trainer t in _trainers.GetAll())
        {
            rows.Add(CreateRow(t, "Trainer"));
        }
        return rows;
    }

    /// <summary>Gives a user a new password (at least 6 characters). Administrator only.</summary>
    public void ResetPassword(string username, string newPassword)
    {
        CheckAdmin();
        if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
        {
            throw new ValidationException("The new password needs at least 6 characters.");
        }
        BasicUser member = FindMember(username);
        if (member != null)
        {
            member.Password = PasswordHasher.Hash(newPassword);
            _users.Update(member);
            return;
        }
        Trainer trainer = FindTrainer(username);
        if (trainer == null)
        {
            throw new ValidationException("The user does not exist.");
        }
        trainer.Password = PasswordHasher.Hash(newPassword);
        _trainers.Update(trainer);
    }

    /// <summary>Activates (true) or deactivates (false) a user. Administrator only.</summary>
    public void SetActive(string username, bool active)
    {
        CheckAdmin();
        BasicUser member = FindMember(username);
        if (member != null)
        {
            member.IsActive = active;
            _users.Update(member);
            return;
        }
        Trainer trainer = FindTrainer(username);
        if (trainer == null)
        {
            throw new ValidationException("The user does not exist.");
        }
        trainer.IsActive = active;
        _trainers.Update(trainer);
    }

    /// <summary>Looks for a member by username.</summary>
    private BasicUser FindMember(string username)
    {
        foreach (BasicUser u in _users.GetAll())
        {
            if (u.Username == username)
            {
                return u;
            }
        }
        return null;
    }

    /// <summary>Looks for a trainer by username.</summary>
    private Trainer FindTrainer(string username)
    {
        foreach (Trainer t in _trainers.GetAll())
        {
            if (t.Username == username)
            {
                return t;
            }
        }
        return null;
    }

    /// <summary>Builds one table row.</summary>
    private static UserRow CreateRow(User user, string role)
    {
        UserRow row = new UserRow();
        row.Username = user.Username;
        row.Name = user.Name;
        row.Role = role;
        row.Active = user.IsActive;
        return row;
    }

    /// <summary>Throws if the logged user is not the administrator.</summary>
    private void CheckAdmin()
    {
        if (!_session.IsAdmin())
        {
            throw new ValidationException("Only the administrator can do this.");
        }
    }
}
