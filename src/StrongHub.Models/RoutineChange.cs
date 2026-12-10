namespace StrongHub.Models;

/// <summary>
/// Records that the weight of an exercise was changed in a routine.
/// </summary>
public class RoutineChange : IEntity
{
    /// <summary>Unique number of the change.</summary>
    public int Id { get; set; }

    /// <summary>Routine that was edited.</summary>
    public int RoutineId { get; set; }

    /// <summary>Member that owns the routine.</summary>
    public int UserId { get; set; }

    /// <summary>Name of the exercise that changed.</summary>
    public string ExerciseName { get; set; }

    /// <summary>Day the change was made.</summary>
    public DateTime Date { get; set; }

    /// <summary>Weight before the change.</summary>
    public double OldWeightKg { get; set; }

    /// <summary>Weight after the change.</summary>
    public double NewWeightKg { get; set; }
}
