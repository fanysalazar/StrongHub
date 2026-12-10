namespace StrongHub.Controllers;

// Rows are small classes made only to show data in the tables (DataGridView).
// Each public property becomes one column.

/// <summary>Row of the trainers table.</summary>
public class TrainerRow
{
    /// <summary>Trainer id.</summary>
    public int Id { get; set; }
    /// <summary>Trainer name.</summary>
    public string Name { get; set; }
    /// <summary>"Personal" or "Gym".</summary>
    public string Type { get; set; }
}

/// <summary>Row of the routines table (manage routines).</summary>
public class RoutineRow
{
    /// <summary>Routine id.</summary>
    public int Id { get; set; }
    /// <summary>Member name.</summary>
    public string Member { get; set; }
    /// <summary>Routine name.</summary>
    public string Name { get; set; }
    /// <summary>First day.</summary>
    public string Start { get; set; }
    /// <summary>Last day.</summary>
    public string End { get; set; }
    /// <summary>Number of exercises.</summary>
    public int Exercises { get; set; }
}

/// <summary>Row of the "latest routines" table.</summary>
public class LatestRoutineRow
{
    /// <summary>Routine name.</summary>
    public string Name { get; set; }
    /// <summary>First day.</summary>
    public string Start { get; set; }
    /// <summary>Last day.</summary>
    public string End { get; set; }
    /// <summary>Upcoming, Active or Finished.</summary>
    public string Status { get; set; }
    /// <summary>Number of exercises.</summary>
    public int Exercises { get; set; }
}

/// <summary>Row of the visits table.</summary>
public class VisitRow
{
    /// <summary>Day of the visit.</summary>
    public string Date { get; set; }
    /// <summary>Class name.</summary>
    public string Class { get; set; }
}

/// <summary>Row of the measurements table.</summary>
public class MeasurementRow
{
    /// <summary>Day of the measurement.</summary>
    public string Date { get; set; }
    /// <summary>Weight in kg.</summary>
    public double WeightKg { get; set; }
    /// <summary>Body fat percentage.</summary>
    public double BodyFatPercent { get; set; }
    /// <summary>Muscle mass in kg.</summary>
    public double MuscleKg { get; set; }
}

/// <summary>Row of the routine changes table.</summary>
public class ChangeRow
{
    /// <summary>Day of the change.</summary>
    public string Date { get; set; }
    /// <summary>Exercise changed.</summary>
    public string Exercise { get; set; }
    /// <summary>Weight before.</summary>
    public double OldWeightKg { get; set; }
    /// <summary>Weight after.</summary>
    public double NewWeightKg { get; set; }
}

/// <summary>Row of the badges table (member view).</summary>
public class BadgeRow
{
    /// <summary>Day the badge was given.</summary>
    public string Date { get; set; }
    /// <summary>Achievement or Shame.</summary>
    public string Type { get; set; }
    /// <summary>Badge name.</summary>
    public string Name { get; set; }
    /// <summary>Why it was given.</summary>
    public string Message { get; set; }
}

/// <summary>Row of the notifications table.</summary>
public class NotificationRow
{
    /// <summary>Day of the notification.</summary>
    public string Date { get; set; }
    /// <summary>Kind of notification.</summary>
    public string Type { get; set; }
    /// <summary>Text.</summary>
    public string Message { get; set; }
}

/// <summary>Row of the shame badges table (trainer view).</summary>
public class ShameRow
{
    /// <summary>Member name.</summary>
    public string Member { get; set; }
    /// <summary>Badge name.</summary>
    public string Badge { get; set; }
    /// <summary>Why it was given.</summary>
    public string Message { get; set; }
    /// <summary>Period start.</summary>
    public string From { get; set; }
    /// <summary>Period end.</summary>
    public string To { get; set; }
}

/// <summary>Row of the evolution table (first vs last measurement).</summary>
public class StatRow
{
    /// <summary>Member name.</summary>
    public string Member { get; set; }
    /// <summary>First value of the period.</summary>
    public double First { get; set; }
    /// <summary>Last value of the period.</summary>
    public double Last { get; set; }
    /// <summary>Difference (Last - First).</summary>
    public double Change { get; set; }
    /// <summary>Which value is measured.</summary>
    public string Measure { get; set; }
}

/// <summary>Row of the ranking table.</summary>
public class RankingRow
{
    /// <summary>Position (1 = first).</summary>
    public int Position { get; set; }
    /// <summary>Member name.</summary>
    public string Member { get; set; }
    /// <summary>Visits in the period.</summary>
    public int Visits { get; set; }
}

/// <summary>Row of the payments table.</summary>
public class PaymentRow
{
    /// <summary>Payment id.</summary>
    public int Id { get; set; }
    /// <summary>Member name.</summary>
    public string Member { get; set; }
    /// <summary>What is charged.</summary>
    public string Description { get; set; }
    /// <summary>Amount to pay.</summary>
    public decimal Amount { get; set; }
    /// <summary>Last day to pay.</summary>
    public string DueDate { get; set; }
    /// <summary>Pending or Paid.</summary>
    public string Status { get; set; }
}

/// <summary>Row of the user maintenance table (administrator).</summary>
public class UserRow
{
    /// <summary>Username, used to find the user.</summary>
    public string Username { get; set; }
    /// <summary>Full name.</summary>
    public string Name { get; set; }
    /// <summary>Member or Trainer.</summary>
    public string Role { get; set; }
    /// <summary>true = can log in.</summary>
    public bool Active { get; set; }
}
