using StrongHub.Data;
using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// Gives badges. Achievement badges are for members who do well,
/// shame badges are given by trainers to members who do not.
/// </summary>
public class BadgeController
{
    private readonly IRepository<Badge> _badges;
    private readonly IRepository<BasicUser> _users;
    private readonly IRepository<Visit> _visits;
    private readonly IRepository<Measurement> _measurements;
    private readonly Session _session;

    /// <summary>Creates the controller with the data it needs.</summary>
    public BadgeController(IRepository<Badge> badges, IRepository<BasicUser> users,
        IRepository<Visit> visits, IRepository<Measurement> measurements, Session session)
    {
        _badges = badges;
        _users = users;
        _visits = visits;
        _measurements = measurements;
        _session = session;
    }

    /// <summary>
    /// Checks the achievements of the logged member and saves the new ones.
    /// </summary>
    /// <returns>How many new badges were given.</returns>
    public int CheckAchievements()
    {
        BasicUser member = _session.GetMember();
        if (member == null)
        {
            return 0;
        }
        int created = 0;
        Measurement last = GetLastMeasurement(member.Id, DateTime.Today);

        if (last != null && member.GoalMuscleKg > 0 && last.MuscleKg >= member.GoalMuscleKg
            && GiveAchievement(member, "Muscle goal reached", "You reached your muscle mass goal."))
        {
            created++;
        }
        if (last != null && member.GoalBodyFatPercent > 0 && last.BodyFatPercent <= member.GoalBodyFatPercent
            && GiveAchievement(member, "Body fat goal reached", "You reached your body fat goal."))
        {
            created++;
        }

        int visits = VisitCounter.Count(_visits.GetAll(), member.Id, DateTime.Today.AddDays(-30), DateTime.Today);
        if (visits >= 6 && GiveAchievement(member, "Regular visitor", "6 or more visits in the last 30 days."))
        {
            created++;
        }
        if (visits >= 12 && GiveAchievement(member, "Gym devotee", "12 or more visits in the last 30 days."))
        {
            created++;
        }
        return created;
    }

    /// <summary>
    /// Trainers only. Evaluates all members in the period and saves shame badges:
    /// "Fewest visits" (the 10 members with fewest visits), "No progress registered"
    /// (no measurements in the period) and "Goals not met".
    /// </summary>
    /// <returns>How many new badges were given.</returns>
    public int AssignShameBadges(DateTime start, DateTime end)
    {
        if (_session.GetTrainer() == null)
        {
            throw new ValidationException("Only trainers can give shame badges.");
        }
        if (start.Date > end.Date)
        {
            throw new ValidationException("The start date cannot be after the end date.");
        }

        List<BasicUser> members = _users.GetAll();
        int created = 0;

        // 1. The 10 members with fewest visits
        List<MemberVisits> ranking = VisitCounter.Rank(members, _visits.GetAll(), start, end, false);
        for (int i = 0; i < ranking.Count && i < 10; i++)
        {
            if (GiveShame(ranking[i].Member, "Fewest visits", "Only " + ranking[i].Visits + " visits in the period.", start, end))
            {
                created++;
            }
        }

        // 2. Members without measurements, and 3. members who did not reach their goals
        foreach (BasicUser m in members)
        {
            int measurementsInPeriod = 0;
            foreach (Measurement x in _measurements.GetAll())
            {
                if (x.UserId == m.Id && x.Date.Date >= start.Date && x.Date.Date <= end.Date)
                {
                    measurementsInPeriod++;
                }
            }
            bool hasGoals = m.GoalMuscleKg > 0 || m.GoalBodyFatPercent > 0;
            if (measurementsInPeriod == 0 && hasGoals
                && GiveShame(m, "No progress registered", "No measurements in the period.", start, end))
            {
                created++;
            }

            Measurement last = GetLastMeasurement(m.Id, end);
            if (last != null && m.GoalMuscleKg > 0 && m.GoalBodyFatPercent > 0
                && last.MuscleKg < m.GoalMuscleKg && last.BodyFatPercent > m.GoalBodyFatPercent
                && GiveShame(m, "Goals not met", "Muscle and body fat goals are not reached.", start, end))
            {
                created++;
            }
        }
        return created;
    }

    /// <summary>Returns all the shame badges with the member name (trainer view).</summary>
    public List<ShameRow> GetShameRows()
    {
        List<ShameRow> rows = new List<ShameRow>();
        foreach (Badge b in _badges.GetAll())
        {
            if (b.Type != "Shame")
            {
                continue;
            }
            BasicUser member = _users.GetById(b.UserId);
            ShameRow row = new ShameRow();
            row.Member = member == null ? "(unknown)" : member.Name;
            row.Badge = b.Name;
            row.Message = b.Message;
            row.From = b.PeriodStart.ToString("yyyy-MM-dd");
            row.To = b.PeriodEnd.ToString("yyyy-MM-dd");
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>Returns the badges of the logged member, newest first.</summary>
    public List<BadgeRow> GetMyBadges()
    {
        List<Badge> mine = new List<Badge>();
        BasicUser member = _session.GetMember();
        if (member != null)
        {
            foreach (Badge b in _badges.GetAll())
            {
                if (b.UserId == member.Id)
                {
                    mine.Add(b);
                }
            }
        }
        mine.Sort((a, b) => b.Date.CompareTo(a.Date));

        List<BadgeRow> rows = new List<BadgeRow>();
        foreach (Badge b in mine)
        {
            BadgeRow row = new BadgeRow();
            row.Date = b.Date.ToString("yyyy-MM-dd");
            row.Type = b.Type;
            row.Name = b.Name;
            row.Message = b.Message;
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>Last measurement of a member on or before a date. Null if there is none.</summary>
    private Measurement GetLastMeasurement(int userId, DateTime until)
    {
        Measurement last = null;
        foreach (Measurement m in _measurements.GetAll())
        {
            if (m.UserId == userId && m.Date.Date <= until.Date
                && (last == null || m.Date > last.Date))
            {
                last = m;
            }
        }
        return last;
    }

    /// <summary>Saves an achievement if the member does not have it yet. Returns true if it was saved.</summary>
    private bool GiveAchievement(BasicUser member, string name, string message)
    {
        foreach (Badge b in _badges.GetAll())
        {
            if (b.UserId == member.Id && b.Type == "Achievement" && b.Name == name)
            {
                return false;
            }
        }
        Badge badge = new Badge();
        badge.UserId = member.Id;
        badge.Name = name;
        badge.Type = "Achievement";
        badge.Message = message;
        badge.Date = DateTime.Today;
        _badges.Add(badge);
        return true;
    }

    /// <summary>Saves a shame badge if the same one does not exist for that period. Returns true if saved.</summary>
    private bool GiveShame(BasicUser member, string name, string message, DateTime start, DateTime end)
    {
        foreach (Badge b in _badges.GetAll())
        {
            if (b.UserId == member.Id && b.Type == "Shame" && b.Name == name
                && b.PeriodStart.Date == start.Date && b.PeriodEnd.Date == end.Date)
            {
                return false;
            }
        }
        Badge badge = new Badge();
        badge.UserId = member.Id;
        badge.Name = name;
        badge.Type = "Shame";
        badge.Message = message;
        badge.Date = DateTime.Today;
        badge.PeriodStart = start.Date;
        badge.PeriodEnd = end.Date;
        _badges.Add(badge);
        return true;
    }
}
