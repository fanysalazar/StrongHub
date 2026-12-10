using StrongHub.Data;
using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// Create, edit, list and delete routines. Only trainers can change routines.
/// </summary>
public class RoutineController
{
    private readonly IRepository<Routine> _routines;
    private readonly IRepository<RoutineChange> _changes;
    private readonly IRepository<BasicUser> _users;
    private readonly NotificationController _notifications;
    private readonly Session _session;

    /// <summary>Creates the controller with the data it needs.</summary>
    public RoutineController(IRepository<Routine> routines, IRepository<RoutineChange> changes,
        IRepository<BasicUser> users, NotificationController notifications, Session session)
    {
        _routines = routines;
        _changes = changes;
        _users = users;
        _notifications = notifications;
        _session = session;
    }

    /// <summary>Returns all the members.</summary>
    public List<BasicUser> GetMembers()
    {
        return _users.GetAll();
    }

    /// <summary>
    /// Returns the routines as table rows.
    /// </summary>
    /// <param name="memberId">Only this member. Use 0 for all members.</param>
    /// <param name="onlyMine">true = only routines created by the logged trainer.</param>
    public List<RoutineRow> GetRoutineRows(int memberId, bool onlyMine)
    {
        List<RoutineRow> rows = new List<RoutineRow>();
        foreach (Routine r in _routines.GetAll())
        {
            if (memberId != 0 && r.UserId != memberId)
            {
                continue;
            }
            if (onlyMine && (_session.GetTrainer() == null || r.TrainerId != _session.GetTrainer().Id))
            {
                continue;
            }
            BasicUser member = _users.GetById(r.UserId);
            RoutineRow row = new RoutineRow();
            row.Id = r.Id;
            row.Member = member == null ? "(unknown)" : member.Name;
            row.Name = r.Name;
            row.Start = r.StartDate.ToString("yyyy-MM-dd");
            row.End = r.EndDate.ToString("yyyy-MM-dd");
            row.Exercises = r.Exercises.Count;
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>Returns one routine. Throws ValidationException if it does not exist.</summary>
    public Routine GetRoutine(int id)
    {
        Routine routine = _routines.GetById(id);
        if (routine == null)
        {
            throw new ValidationException("The routine does not exist.");
        }
        return routine;
    }

    /// <summary>Two weights closer than this (in kg) are considered the same.</summary>
    private const double WeightTolerance = 0.001;

    /// <summary>
    /// Builds an exercise from the text boxes after validating them.
    /// Sets 1-20, repetitions 1-100, weight 0-500 kg.
    /// </summary>
    public static Exercise CreateExercise(string name, string setsText, string repsText, string weightText)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationException("The exercise name is required.");
        }
        int sets;
        if (!int.TryParse(setsText, out sets) || sets < 1 || sets > 20)
        {
            throw new ValidationException("Sets must be a number between 1 and 20.");
        }
        int reps;
        if (!int.TryParse(repsText, out reps) || reps < 1 || reps > 100)
        {
            throw new ValidationException("Repetitions must be a number between 1 and 100.");
        }
        double weight;
        string fixedWeight = (weightText ?? "").Trim().Replace(',', '.');
        if (!double.TryParse(fixedWeight, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out weight) || weight < 0 || weight > 500)
        {
            throw new ValidationException("Weight must be a number between 0 and 500 kg.");
        }

        Exercise exercise = new Exercise();
        exercise.Name = name.Trim();
        exercise.Sets = sets;
        exercise.Reps = reps;
        exercise.WeightKg = weight;
        return exercise;
    }

    /// <summary>
    /// Creates a routine for a member and sends the member a notification.
    /// Only trainers can do this.
    /// </summary>
    public void AddRoutine(int memberId, string name, DateTime start, DateTime end, List<Exercise> exercises)
    {
        Trainer trainer = _session.GetTrainer();
        if (trainer == null)
        {
            throw new ValidationException("Only trainers can create routines.");
        }
        BasicUser member = _users.GetById(memberId);
        if (member == null)
        {
            throw new ValidationException("Select a member.");
        }
        CheckRoutineData(name, start, end, exercises);

        Routine routine = new Routine();
        routine.UserId = memberId;
        routine.TrainerId = trainer.Id;
        routine.Name = name.Trim();
        routine.StartDate = start.Date;
        routine.EndDate = end.Date;
        routine.Exercises = new List<Exercise>(exercises);
        _routines.Add(routine);

        _notifications.Add(member.Username, "New routine", "Your trainer created the routine \"" + routine.Name + "\".");
    }

    /// <summary>
    /// Edits a routine. If the weight of an exercise changed, the change is saved
    /// in the history. The old exercises are compared BEFORE they are replaced.
    /// </summary>
    public void UpdateRoutine(int routineId, string name, DateTime start, DateTime end, List<Exercise> exercises)
    {
        if (_session.GetTrainer() == null)
        {
            throw new ValidationException("Only trainers can edit routines.");
        }
        Routine routine = GetRoutine(routineId);
        CheckRoutineData(name, start, end, exercises);

        // Look for weight changes comparing old and new exercises with the same name
        foreach (Exercise newExercise in exercises)
        {
            foreach (Exercise oldExercise in routine.Exercises)
            {
                if (oldExercise.Name == newExercise.Name && Math.Abs(oldExercise.WeightKg - newExercise.WeightKg) > WeightTolerance)
                {
                    RoutineChange change = new RoutineChange();
                    change.RoutineId = routine.Id;
                    change.UserId = routine.UserId;
                    change.ExerciseName = newExercise.Name;
                    change.Date = DateTime.Today;
                    change.OldWeightKg = oldExercise.WeightKg;
                    change.NewWeightKg = newExercise.WeightKg;
                    _changes.Add(change);
                }
            }
        }

        routine.Name = name.Trim();
        routine.StartDate = start.Date;
        routine.EndDate = end.Date;
        routine.Exercises = new List<Exercise>(exercises);
        _routines.Update(routine);
    }

    /// <summary>Deletes a routine. Only trainers can do this.</summary>
    public void DeleteRoutine(int routineId)
    {
        if (_session.GetTrainer() == null)
        {
            throw new ValidationException("Only trainers can delete routines.");
        }
        _routines.Delete(routineId);
    }

    /// <summary>Checks the data of a routine: name, dates and number of exercises.</summary>
    private static void CheckRoutineData(string name, DateTime start, DateTime end, List<Exercise> exercises)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 3)
        {
            throw new ValidationException("The routine name needs at least 3 characters.");
        }
        if (start.Date > end.Date)
        {
            throw new ValidationException("The start date cannot be after the end date.");
        }
        if (exercises == null || exercises.Count < 1 || exercises.Count > 20)
        {
            throw new ValidationException("A routine needs between 1 and 20 exercises.");
        }
    }
}
