namespace StrongHub.Models;

/// <summary>
/// A message for a user (new routine, rest advice, trainer alert...).
/// </summary>
public class Notification : IEntity
{
    /// <summary>Unique number of the notification.</summary>
    public int Id { get; set; }

    /// <summary>Username of the person that receives it.</summary>
    public string Username { get; set; }

    /// <summary>Kind of notification, for example "Rest".</summary>
    public string Type { get; set; }

    /// <summary>Text of the notification.</summary>
    public string Message { get; set; }

    /// <summary>Day it was created.</summary>
    public DateTime Date { get; set; }
}
