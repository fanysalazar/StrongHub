using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>A member with the number of visits in a period.</summary>
public class MemberVisits
{
    /// <summary>The member.</summary>
    public BasicUser Member { get; set; }
    /// <summary>Visits in the period.</summary>
    public int Visits { get; set; }
}

/// <summary>
/// Helper that counts visits. Used by the badges and the statistics, so the
/// counting code is written only once.
/// </summary>
public static class VisitCounter
{
    /// <summary>Counts the visits of one member between two dates (both included).</summary>
    public static int Count(List<Visit> visits, int userId, DateTime start, DateTime end)
    {
        int total = 0;
        foreach (Visit v in visits)
        {
            if (v.UserId == userId && v.Date.Date >= start.Date && v.Date.Date <= end.Date)
            {
                total++;
            }
        }
        return total;
    }

    /// <summary>
    /// Counts the visits of every member and sorts them.
    /// </summary>
    /// <param name="mostFirst">true = most visits first, false = fewest visits first.</param>
    public static List<MemberVisits> Rank(List<BasicUser> members, List<Visit> visits, DateTime start, DateTime end, bool mostFirst)
    {
        List<MemberVisits> list = new List<MemberVisits>();
        foreach (BasicUser m in members)
        {
            MemberVisits item = new MemberVisits();
            item.Member = m;
            item.Visits = Count(visits, m.Id, start, end);
            list.Add(item);
        }
        if (mostFirst)
        {
            list.Sort((a, b) => b.Visits.CompareTo(a.Visits));
        }
        else
        {
            list.Sort((a, b) => a.Visits.CompareTo(b.Visits));
        }
        return list;
    }
}
