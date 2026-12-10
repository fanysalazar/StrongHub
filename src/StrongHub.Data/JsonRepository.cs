using System.Text.Json;
using StrongHub.Models;

namespace StrongHub.Data;

/// <summary>
/// Saves the records of one type in one JSON file.
/// The file is read once when the object is created and written after every change.
/// </summary>
/// <typeparam name="T">Kind of record.</typeparam>
public class JsonRepository<T> : IRepository<T> where T : IEntity
{
    private readonly string _path;
    private readonly List<T> _items;
    private readonly JsonSerializerOptions _options;

    /// <summary>
    /// Creates the repository and loads the file. If the file does not exist the list starts empty.
    /// </summary>
    /// <param name="path">Full path of the JSON file.</param>
    public JsonRepository(string path)
    {
        _path = path;
        _options = new JsonSerializerOptions();
        _options.PropertyNameCaseInsensitive = true;
        _options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        _options.WriteIndented = true;
        _items = Load();
    }

    /// <summary>Returns a copy of the list so outside code cannot break it.</summary>
    public List<T> GetAll()
    {
        return new List<T>(_items);
    }

    /// <summary>Looks for the record with that id.</summary>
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

    /// <summary>Gives the record the next free Id, adds it and saves the file.</summary>
    public void Add(T item)
    {
        int biggestId = _items.Select(other => other.Id).DefaultIfEmpty(0).Max();
        item.Id = biggestId + 1;
        _items.Add(item);
        Save();
    }

    /// <summary>Replaces the record with the same Id. Throws if it does not exist.</summary>
    public void Update(T item)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].Id == item.Id)
            {
                _items[i] = item;
                Save();
                return;
            }
        }
        throw new DataAccessException("Record " + item.Id + " was not found.");
    }

    /// <summary>Removes the record with that id. Throws if it does not exist.</summary>
    public void Delete(int id)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].Id == id)
            {
                _items.RemoveAt(i);
                Save();
                return;
            }
        }
        throw new DataAccessException("Record " + id + " was not found.");
    }

    /// <summary>Reads the file. Returns an empty list if the file is missing.</summary>
    private List<T> Load()
    {
        if (!File.Exists(_path))
        {
            return new List<T>();
        }
        try
        {
            string json = File.ReadAllText(_path);
            List<T> list = JsonSerializer.Deserialize<List<T>>(json, _options);
            if (list == null)
            {
                return new List<T>();
            }
            return list;
        }
        catch (Exception ex) when (ex is IOException || ex is JsonException || ex is UnauthorizedAccessException)
        {
            throw new DataAccessException("The file " + _path + " could not be read.", ex);
        }
    }

    /// <summary>Writes the whole list to the file.</summary>
    private void Save()
    {
        try
        {
            string folder = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }
            string json = JsonSerializer.Serialize(_items, _options);
            File.WriteAllText(_path, json);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            throw new DataAccessException("The file " + _path + " could not be saved.", ex);
        }
    }
}
