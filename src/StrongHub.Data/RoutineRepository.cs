using Microsoft.EntityFrameworkCore;
using StrongHub.Models;

namespace StrongHub.Data;

/// <summary>
/// Repository for routines. A routine also needs its exercises (another table),
/// so reading and updating are a little different from the generic repository.
/// </summary>
public class RoutineRepository : EfRepository<Routine>
{
    /// <summary>Creates the repository.</summary>
    public RoutineRepository(IDbContextFactory<StrongHubContext> factory) : base(factory)
    {
    }

    /// <summary>Returns all the routines, each one with its exercises.</summary>
    public override List<Routine> GetAll()
    {
        using (StrongHubContext context = Factory.CreateDbContext())
        {
            return context.Routines.AsNoTracking().Include(r => r.Exercises).ToList();
        }
    }

    /// <summary>Returns one routine with its exercises, or null.</summary>
    public override Routine GetById(int id)
    {
        using (StrongHubContext context = Factory.CreateDbContext())
        {
            return context.Routines.AsNoTracking().Include(r => r.Exercises).FirstOrDefault(r => r.Id == id);
        }
    }

    /// <summary>
    /// Updates the routine data, deletes the old exercises and inserts the new ones.
    /// </summary>
    public override void Update(Routine item)
    {
        try
        {
            using (StrongHubContext context = Factory.CreateDbContext())
            {
                Routine saved = context.Routines.FirstOrDefault(r => r.Id == item.Id);
                if (saved == null)
                {
                    throw new DataAccessException("Record " + item.Id + " was not found.");
                }
                saved.UserId = item.UserId;
                saved.TrainerId = item.TrainerId;
                saved.Name = item.Name;
                saved.StartDate = item.StartDate;
                saved.EndDate = item.EndDate;

                List<Exercise> oldExercises = context.Exercises.Where(e => e.RoutineId == item.Id).ToList();
                context.Exercises.RemoveRange(oldExercises);

                foreach (Exercise e in item.Exercises)
                {
                    Exercise copy = new Exercise();
                    copy.RoutineId = item.Id;
                    copy.Name = e.Name;
                    copy.Sets = e.Sets;
                    copy.Reps = e.Reps;
                    copy.WeightKg = e.WeightKg;
                    context.Exercises.Add(copy);
                }
                context.SaveChanges();
            }
        }
        catch (DbUpdateException ex)
        {
            throw new DataAccessException("The routine could not be updated.", ex);
        }
    }
}
