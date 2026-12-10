namespace StrongHub.Models;

/// <summary>
/// Anything that is saved in a JSON file must have an Id.
/// The repository uses this Id to find, update and delete records.
/// </summary>
public interface IEntity
{
    /// <summary>Unique number of the record inside its file.</summary>
    int Id { get; set; }
}
