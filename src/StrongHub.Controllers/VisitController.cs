using StrongHub.Data;
using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// Registers the visits of the logged member to gym classes.
/// </summary>
public class VisitController
{
    private readonly IRepository<Visit> _visits;
    private readonly NotificationController _notifications;
    private readonly Session _session;

    /// <summary>Creates the controller with the data it needs.</summary>
    public VisitController(IRepository<Visit> visits, NotificationController notifications, Session session)
    {
        _visits = visits;
        _notifications = notifications;
        _session = session;
    }

    /// <summary>
    /// Saves a visit. No future dates and no same class twice on the same day.
    /// When the member reaches exactly 5 visits in the week (Monday to Sunday)
    /// a "Rest" notification is created.
    /// </summary>
    /// <returns>Number of visits of that week, including this one.</returns>
    public int RegisterVisit(string className, DateTime date)
    {
        BasicUser member = _session.GetMember();
        if (member == null)
        {
            throw new ValidationException("Only members can register visits.");
        }
        if (string.IsNullOrWhiteSpace(className))
        {
            throw new ValidationException("Select a class.");
        }
        if (date.Date > DateTime.Today)
        {
            throw new ValidationException("The date cannot be in the future.");
        }
        foreach (Visit v in _visits.GetAll())
        {
            if (v.UserId == member.Id && v.ClassName == className && v.Date.Date == date.Date)
            {
                throw new ValidationException("That visit is already registered.");
            }
        }

        Visit visit = new Visit();
        visit.UserId = member.Id;
        visit.ClassName = className;
        visit.Date = date.Date;
        _visits.Add(visit);

        int total = CountWeek(member.Id, date);
        if (total == 5)
        {
            _notifications.Add(member.Username, "Rest", "You already trained 5 times this week. Remember to rest.");
        }
        return total;
    }

    /// <summary>Visits of the logged member in the current week.</summary>
    public int CountThisWeek()
    {
        BasicUser member = _session.GetMember();
        if (member == null)
        {
            return 0;
        }
        return CountWeek(member.Id, DateTime.Today);
    }

    /// <summary>Returns the visits of the logged member, newest first.</summary>
    public List<VisitRow> GetHistory()
    {
        List<Visit> mine = new List<Visit>();
        BasicUser member = _session.GetMember();
        if (member != null)
        {
            foreach (Visit v in _visits.GetAll())
            {
                if (v.UserId == member.Id)
                {
                    mine.Add(v);
                }
            }
        }
        mine.Sort((a, b) => b.Date.CompareTo(a.Date));

        List<VisitRow> rows = new List<VisitRow>();
        foreach (Visit v in mine)
        {
            VisitRow row = new VisitRow();
            row.Date = v.Date.ToString("yyyy-MM-dd");
            row.Class = v.ClassName;
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>Counts the visits of a member in the Monday-Sunday week that contains the date.</summary>
    private int CountWeek(int userId, DateTime date)
    {
        // DayOfWeek: Sunday = 0 ... Saturday = 6. This formula gives 0 for Monday and 6 for Sunday.
        int daysSinceMonday = ((int)date.DayOfWeek + 6) % 7;
        DateTime monday = date.Date.AddDays(-daysSinceMonday);
        DateTime sunday = monday.AddDays(6);
        return VisitCounter.Count(_visits.GetAll(), userId, monday, sunday);
    }
}
