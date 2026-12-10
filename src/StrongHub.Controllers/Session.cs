using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// Remembers who is logged in. One object is shared by all controllers.
/// </summary>
public class Session
{
    /// <summary>The logged user (a BasicUser or a Trainer). Null if nobody is logged.</summary>
    public User CurrentUser { get; set; }

    /// <summary>True when the logged user is a trainer.</summary>
    public bool IsTrainer()
    {
        return CurrentUser is Trainer;
    }

    /// <summary>Returns the logged user as a member, or null if it is a trainer.</summary>
    public BasicUser GetMember()
    {
        return CurrentUser as BasicUser;
    }

    /// <summary>Returns the logged user as a trainer, or null if it is a member.</summary>
    public Trainer GetTrainer()
    {
        return CurrentUser as Trainer;
    }

    /// <summary>True when the logged user is the administrator.</summary>
    public bool IsAdmin()
    {
        return CurrentUser is Admin;
    }

    /// <summary>Closes the session.</summary>
    public void Logout()
    {
        CurrentUser = null;
    }
}
