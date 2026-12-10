namespace StrongHub.Models;

/// <summary>
/// One exercise inside a routine. It is saved in its own table.
/// </summary>
public class Exercise
{
    /// <summary>Unique number of the exercise row (made by the database).</summary>
    public int Id { get; set; }

    /// <summary>Routine that owns this exercise (foreign key).</summary>
    public int RoutineId { get; set; }

    /// <summary>Name of the exercise.</summary>
    public string Name { get; set; }

    /// <summary>Number of sets.</summary>
    public int Sets { get; set; }

    /// <summary>Repetitions per set.</summary>
    public int Reps { get; set; }

    /// <summary>Weight used, in kilograms.</summary>
    public double WeightKg { get; set; }
}
