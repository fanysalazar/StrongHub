using System.Text.Json.Serialization;

namespace StrongHub.Models;

/// <summary>
/// A visit of a member to a gym class.
/// </summary>
public class Visit : IEntity
{
    /// <summary>Unique number of the visit.</summary>
    public int Id { get; set; }

    /// <summary>Member that visited.</summary>
    public int UserId { get; set; }

    /// <summary>Name of the class. In the JSON file the field is called "gymClass".</summary>
    [JsonPropertyName("gymClass")]
    public string ClassName { get; set; }

    /// <summary>Day of the visit.</summary>
    public DateTime Date { get; set; }
}
