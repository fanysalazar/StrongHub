using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// Gives the list of classes of the gym. The classes are fixed, so they are
/// written here and not saved in a file.
/// </summary>
public static class GymClassController
{
    /// <summary>Returns all the gym classes.</summary>
    public static List<GymClass> GetClasses()
    {
        List<GymClass> list = new List<GymClass>();
        list.Add(Create(1, "Crossfit", "High intensity circuit training.", 60));
        list.Add(Create(2, "Open gym", "Free use of the machines and weights.", 90));
        list.Add(Create(3, "Spinning", "Group cycling with music.", 45));
        list.Add(Create(4, "Yoga", "Stretching, balance and breathing.", 60));
        list.Add(Create(5, "Zumba", "Dance workout with Latin rhythms.", 50));
        return list;
    }

    /// <summary>Returns only the names of the classes.</summary>
    public static List<string> GetClassNames()
    {
        List<string> names = new List<string>();
        foreach (GymClass c in GetClasses())
        {
            names.Add(c.Name);
        }
        return names;
    }

    /// <summary>Builds one GymClass object.</summary>
    private static GymClass Create(int id, string name, string description, int minutes)
    {
        GymClass c = new GymClass();
        c.Id = id;
        c.Name = name;
        c.Description = description;
        c.DurationMinutes = minutes;
        return c;
    }
}
