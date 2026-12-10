namespace StrongHub.Models;

/// <summary>
/// A class offered by the gym (Yoga, Zumba, ...).
/// </summary>
public class GymClass
{
    /// <summary>Unique number of the class.</summary>
    public int Id { get; set; }

    /// <summary>Name of the class.</summary>
    public string Name { get; set; }

    /// <summary>Short description of the class.</summary>
    public string Description { get; set; }

    /// <summary>How long the class lasts, in minutes.</summary>
    public int DurationMinutes { get; set; }
}
