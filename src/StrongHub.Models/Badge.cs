namespace StrongHub.Models;

/// <summary>
/// A badge given to a member. Type is "Achievement" (good) or "Shame" (bad).
/// </summary>
public class Badge : IEntity
{
    /// <summary>Unique number of the badge.</summary>
    public int Id { get; set; }

    /// <summary>Member that received the badge.</summary>
    public int UserId { get; set; }

    /// <summary>Name of the badge.</summary>
    public string Name { get; set; }

    /// <summary>"Achievement" or "Shame".</summary>
    public string Type { get; set; }

    /// <summary>Message that explains why the badge was given.</summary>
    public string Message { get; set; }

    /// <summary>Day the badge was given.</summary>
    public DateTime Date { get; set; }

    /// <summary>Start of the period evaluated (only for shame badges).</summary>
    public DateTime PeriodStart { get; set; }

    /// <summary>End of the period evaluated (only for shame badges).</summary>
    public DateTime PeriodEnd { get; set; }
}
