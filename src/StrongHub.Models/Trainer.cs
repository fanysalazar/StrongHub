namespace StrongHub.Models;

/// <summary>
/// A trainer. Can be a "Personal" trainer or a "Gym" trainer.
/// </summary>
public class Trainer : User
{
    /// <summary>Kind of trainer: "Personal" or "Gym".</summary>
    public string Type { get; set; }
}
