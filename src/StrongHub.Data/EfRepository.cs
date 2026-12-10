using Microsoft.EntityFrameworkCore;
using StrongHub.Models;

namespace StrongHub.Data;

/// <summary>
/// Saves the records of one type in the SQLite database.
/// It has the same methods as the old JSON repository, so the controllers did not change.
/// A new context is opened for each operation and closed right after.
/// </summary>
/// <typeparam name="T">Kind of record.</typeparam>
public class EfRepository<T> : IRepository<T> where T : class, IEntity
{
    /// <summary>Factory that creates a database context each time it is needed.</summary>
    protected readonly IDbContextFactory<StrongHubContext> Factory;

    /// <summary>Creates the repository.</summary>
    public EfRepository(IDbContextFactory<StrongHubContext> factory)
    {
        Factory = factory;
    }

    /// <summary>Returns all the records of the table.</summary>
    public virtual List<T> GetAll()
    {
        using (StrongHubContext context = Factory.CreateDbContext())
        {
            return context.Set<T>().AsNoTracking().ToList();
        }
    }

    /// <summary>Returns the record with that id, or null.</summary>
    public virtual T GetById(int id)
    {
        using (StrongHubContext context = Factory.CreateDbContext())
        {
            return context.Set<T>().AsNoTracking().FirstOrDefault(x => x.Id == id);
        }
    }

    /// <summary>Inserts the record. The database gives it the new Id.</summary>
    public virtual void Add(T item)
    {
        try
        {
            using (StrongHubContext context = Factory.CreateDbContext())
            {
                context.Set<T>().Add(item);
                context.SaveChanges();
            }
        }
        catch (DbUpdateException ex)
        {
            throw new DataAccessException("The record could not be saved.", ex);
        }
    }

    /// <summary>Updates the record with the same Id. Throws if it does not exist.</summary>
    public virtual void Update(T item)
    {
        try
        {
            using (StrongHubContext context = Factory.CreateDbContext())
            {
                bool exists = context.Set<T>().AsNoTracking().Any(x => x.Id == item.Id);
                if (!exists)
                {
                    throw new DataAccessException("Record " + item.Id + " was not found.");
                }
                context.Set<T>().Update(item);
                context.SaveChanges();
            }
        }
        catch (DbUpdateException ex)
        {
            throw new DataAccessException("The record could not be updated.", ex);
        }
    }

    /// <summary>Deletes the record with that id. Throws if it does not exist.</summary>
    public virtual void Delete(int id)
    {
        try
        {
            using (StrongHubContext context = Factory.CreateDbContext())
            {
                T item = context.Set<T>().FirstOrDefault(x => x.Id == id);
                if (item == null)
                {
                    throw new DataAccessException("Record " + id + " was not found.");
                }
                context.Set<T>().Remove(item);
                context.SaveChanges();
            }
        }
        catch (DbUpdateException ex)
        {
            throw new DataAccessException("The record could not be deleted.", ex);
        }
    }
}
