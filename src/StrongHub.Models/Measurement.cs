namespace StrongHub.Models;

/// <summary>
/// A body measurement of a member on a given day.
/// </summary>
public class Measurement : IEntity
{
    /// <summary>Unique number of the measurement.</summary>
    public int Id { get; set; }

    /// <summary>Member that was measured.</summary>
    public int UserId { get; set; }

    /// <summary>Day of the measurement.</summary>
    public DateTime Date { get; set; }

    /// <summary>Weight in kilograms.</summary>
    public double WeightKg { get; set; }

    /// <summary>Body fat percentage.</summary>
    public double BodyFatPercent { get; set; }

    /// <summary>Muscle mass in kilograms.</summary>
    public double MuscleKg { get; set; }
}
