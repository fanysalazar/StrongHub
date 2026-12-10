using StrongHub.Data;
using StrongHub.Models;

namespace StrongHub.Tests;

/// <summary>
/// Repository that keeps the records in memory. The tests use it so no file is needed.
/// </summary>
/// <typeparam name="T">Kind of record.</typeparam>
public class InMemoryRepository<T> : IRepository<T> where T : IEntity
{
    private readonly List<T> _items = new List<T>();

    /// <summary>Returns a copy of the list.</summary>
    public List<T> GetAll()
    {
        return new List<T>(_items);
    }

    /// <summary>Finds a record by id, or null.</summary>
    public T GetById(int id)
    {
        foreach (T item in _items)
        {
            if (item.Id == id)
            {
                return item;
            }
        }
        return default(T);
    }

    /// <summary>Adds the record with the next id (biggest id + 1).</summary>
    public void Add(T item)
    {
        int biggest = 0;
        foreach (T other in _items)
        {
            if (other.Id > biggest)
            {
                biggest = other.Id;
            }
        }
        item.Id = biggest + 1;
        _items.Add(item);
    }

    /// <summary>Replaces the record with the same id.</summary>
    public void Update(T item)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].Id == item.Id)
            {
                _items[i] = item;
                return;
            }
        }
        throw new DataAccessException("Not found.");
    }

    /// <summary>Removes the record with that id.</summary>
    public void Delete(int id)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].Id == id)
            {
                _items.RemoveAt(i);
                return;
            }
        }
        throw new DataAccessException("Not found.");
    }
}
