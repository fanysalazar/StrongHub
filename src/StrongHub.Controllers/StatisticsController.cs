using StrongHub.Data;
using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// Statistics: how the logged member evolved and a ranking of visits.
/// </summary>
public class StatisticsController
{
    private readonly IRepository<BasicUser> _users;
    private readonly IRepository<Measurement> _measurements;
    private readonly IRepository<Visit> _visits;
    private readonly Session _session;

    /// <summary>Creates the controller with the data it needs.</summary>
    public StatisticsController(IRepository<BasicUser> users, IRepository<Measurement> measurements,
        IRepository<Visit> visits, Session session)
    {
        _users = users;
        _measurements = measurements;
        _visits = visits;
        _session = session;
    }

    /// <summary>
    /// Compares the first and the last measurement of the logged member in the period
    /// (weight, body fat and muscle). Throws ValidationException if there are fewer than 2 measurements.
    /// </summary>
    public List<StatRow> GetEvolution(DateTime start, DateTime end)
    {
        CheckDates(start, end);
        BasicUser member = _session.GetMember();
        if (member == null)
        {
            throw new ValidationException("Only members have an evolution.");
        }

        // Measurements of the member inside the period, oldest first
        List<Measurement> list = new List<Measurement>();
        foreach (Measurement m in _measurements.GetAll())
        {
            if (m.UserId == member.Id && m.Date.Date >= start.Date && m.Date.Date <= end.Date)
            {
                list.Add(m);
            }
        }
        if (list.Count < 2)
        {
            throw new ValidationException("At least 2 measurements are needed in that period.");
        }
        list.Sort((a, b) => a.Date.CompareTo(b.Date));
        Measurement first = list[0];
        Measurement last = list[list.Count - 1];

        List<StatRow> rows = new List<StatRow>();
        rows.Add(CreateRow(member.Name, "Weight (kg)", first.WeightKg, last.WeightKg));
        rows.Add(CreateRow(member.Name, "Body fat (%)", first.BodyFatPercent, last.BodyFatPercent));
        rows.Add(CreateRow(member.Name, "Muscle (kg)", first.MuscleKg, last.MuscleKg));
        return rows;
    }

    /// <summary>
    /// Returns the 10 members with most (or fewest) visits in the period.
    /// </summary>
    /// <param name="mostVisits">true = most visits first, false = fewest visits first.</param>
    public List<RankingRow> GetRanking(DateTime start, DateTime end, bool mostVisits)
    {
        CheckDates(start, end);
        List<MemberVisits> ranking = VisitCounter.Rank(_users.GetAll(), _visits.GetAll(), start, end, mostVisits);

        List<RankingRow> rows = new List<RankingRow>();
        for (int i = 0; i < ranking.Count && i < 10; i++)
        {
            RankingRow row = new RankingRow();
            row.Position = i + 1;
            row.Member = ranking[i].Member.Name;
            row.Visits = ranking[i].Visits;
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>Short text with the visits of the logged member in the period.</summary>
    public string GetMySummary(DateTime start, DateTime end)
    {
        CheckDates(start, end);
        BasicUser member = _session.GetMember();
        if (member == null)
        {
            throw new ValidationException("Only members have a summary.");
        }
        int visits = VisitCounter.Count(_visits.GetAll(), member.Id, start, end);
        return "Visits in the period: " + visits;
    }

    /// <summary>Checks that the start is not after the end and the end is not in the future.</summary>
    public static void CheckDates(DateTime start, DateTime end)
    {
        if (start.Date > end.Date)
        {
            throw new ValidationException("The start date cannot be after the end date.");
        }
        if (end.Date > DateTime.Today)
        {
            throw new ValidationException("The end date cannot be in the future.");
        }
    }

    /// <summary>Builds one row of the evolution table.</summary>
    private static StatRow CreateRow(string member, string measure, double first, double last)
    {
        StatRow row = new StatRow();
        row.Member = member;
        row.Measure = measure;
        row.First = first;
        row.Last = last;
        row.Change = Math.Round(last - first, 2);
        return row;
    }
}
