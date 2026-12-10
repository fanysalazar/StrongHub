using StrongHub.Models;

namespace StrongHub.Data;

/// <summary>
/// Contract to save and read records. Controllers only know this interface,
/// so the storage (JSON file, memory in tests) can be changed without touching them.
/// </summary>
/// <typeparam name="T">Kind of record, for example BasicUser.</typeparam>
public interface IRepository<T> where T : IEntity
{
    /// <summary>Returns all the records.</summary>
    List<T> GetAll();

    /// <summary>Returns the record with that id, or null if it does not exist.</summary>
    T GetById(int id);

    /// <summary>Adds a record and gives it a new Id.</summary>
    void Add(T item);

    /// <summary>Replaces the saved record that has the same Id.</summary>
    void Update(T item);

    /// <summary>Deletes the record with that id.</summary>
    void Delete(int id);
}
