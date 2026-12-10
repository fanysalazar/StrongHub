namespace StrongHub.Models;

/// <summary>
/// A training routine that a trainer creates for a member.
/// </summary>
public class Routine : IEntity
{
    /// <summary>Unique number of the routine.</summary>
    public int Id { get; set; }

    /// <summary>Member that owns the routine.</summary>
    public int UserId { get; set; }

    /// <summary>Trainer that created the routine.</summary>
    public int TrainerId { get; set; }

    /// <summary>Name of the routine.</summary>
    public string Name { get; set; }

    /// <summary>First day of the routine.</summary>
    public DateTime StartDate { get; set; }

    /// <summary>Last day of the routine.</summary>
    public DateTime EndDate { get; set; }

    /// <summary>Exercises that belong to the routine.</summary>
    public List<Exercise> Exercises { get; set; } = new List<Exercise>();
}
