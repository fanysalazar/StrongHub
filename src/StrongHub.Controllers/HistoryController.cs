using StrongHub.Data;
using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// Gives the history of the logged member: routines, measurements and routine changes.
/// </summary>
public class HistoryController
{
    private readonly IRepository<Routine> _routines;
    private readonly IRepository<Measurement> _measurements;
    private readonly IRepository<RoutineChange> _changes;
    private readonly Session _session;

    /// <summary>Creates the controller with the data it needs.</summary>
    public HistoryController(IRepository<Routine> routines, IRepository<Measurement> measurements,
        IRepository<RoutineChange> changes, Session session)
    {
        _routines = routines;
        _measurements = measurements;
        _changes = changes;
        _session = session;
    }

    /// <summary>
    /// Returns the 5 most recent routines of the member.
    /// Status is Upcoming (not started), Active (today is inside the dates) or Finished.
    /// </summary>
    public List<LatestRoutineRow> GetLatestRoutines()
    {
        List<Routine> mine = new List<Routine>();
        BasicUser member = _session.GetMember();
        if (member != null)
        {
            foreach (Routine r in _routines.GetAll())
            {
                if (r.UserId == member.Id)
                {
                    mine.Add(r);
                }
            }
        }
        mine.Sort((a, b) => b.StartDate.CompareTo(a.StartDate));

        List<LatestRoutineRow> rows = new List<LatestRoutineRow>();
        for (int i = 0; i < mine.Count && i < 5; i++)
        {
            Routine r = mine[i];
            LatestRoutineRow row = new LatestRoutineRow();
            row.Name = r.Name;
            row.Start = r.StartDate.ToString("yyyy-MM-dd");
            row.End = r.EndDate.ToString("yyyy-MM-dd");
            row.Exercises = r.Exercises.Count;
            if (r.StartDate.Date > DateTime.Today)
            {
                row.Status = "Upcoming";
            }
            else if (r.EndDate.Date < DateTime.Today)
            {
                row.Status = "Finished";
            }
            else
            {
                row.Status = "Active";
            }
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>
    /// Returns the routines of the member that are active today (today is between
    /// the start and the end date), with their exercises.
    /// </summary>
    public List<Routine> GetCurrentRoutines()
    {
        List<Routine> current = new List<Routine>();
        BasicUser member = _session.GetMember();
        if (member == null)
        {
            return current;
        }
        foreach (Routine r in _routines.GetAll())
        {
            if (r.UserId == member.Id && r.StartDate.Date <= DateTime.Today && r.EndDate.Date >= DateTime.Today)
            {
                current.Add(r);
            }
        }
        return current;
    }

    /// <summary>Returns the measurements of the member, newest first.</summary>
    public List<MeasurementRow> GetMeasurements()
    {
        List<Measurement> mine = new List<Measurement>();
        BasicUser member = _session.GetMember();
        if (member != null)
        {
            foreach (Measurement m in _measurements.GetAll())
            {
                if (m.UserId == member.Id)
                {
                    mine.Add(m);
                }
            }
        }
        mine.Sort((a, b) => b.Date.CompareTo(a.Date));

        List<MeasurementRow> rows = new List<MeasurementRow>();
        foreach (Measurement m in mine)
        {
            MeasurementRow row = new MeasurementRow();
            row.Date = m.Date.ToString("yyyy-MM-dd");
            row.WeightKg = m.WeightKg;
            row.BodyFatPercent = m.BodyFatPercent;
            row.MuscleKg = m.MuscleKg;
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>Returns the weight changes made to the routines of the member, newest first.</summary>
    public List<ChangeRow> GetChanges()
    {
        List<RoutineChange> mine = new List<RoutineChange>();
        BasicUser member = _session.GetMember();
        if (member != null)
        {
            foreach (RoutineChange c in _changes.GetAll())
            {
                if (c.UserId == member.Id)
                {
                    mine.Add(c);
                }
            }
        }
        mine.Sort((a, b) => b.Date.CompareTo(a.Date));

        List<ChangeRow> rows = new List<ChangeRow>();
        foreach (RoutineChange c in mine)
        {
            ChangeRow row = new ChangeRow();
            row.Date = c.Date.ToString("yyyy-MM-dd");
            row.Exercise = c.ExerciseName;
            row.OldWeightKg = c.OldWeightKg;
            row.NewWeightKg = c.NewWeightKg;
            rows.Add(row);
        }
        return rows;
    }
}
