namespace StrongHub.Models;

/// <summary>
/// Base class for every person that can enter the system.
/// BasicUser (gym member), Trainer and Admin inherit from it.
/// </summary>
public abstract class User : IEntity
{
    /// <summary>Unique number of the user.</summary>
    public int Id { get; set; }

    /// <summary>Full name of the user.</summary>
    public string Name { get; set; }

    /// <summary>Name used to log in.</summary>
    public string Username { get; set; }

    /// <summary>Password saved as a SHA-256 hash (never as plain text).</summary>
    public string Password { get; set; }

    /// <summary>A deactivated user (false) cannot log in.</summary>
    public bool IsActive { get; set; } = true;
}
