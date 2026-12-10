namespace StrongHub.Models;

/// <summary>
/// A monthly fee that a member has to pay.
/// </summary>
public class Payment : IEntity
{
    /// <summary>Unique number of the payment.</summary>
    public int Id { get; set; }

    /// <summary>Member that has to pay.</summary>
    public int UserId { get; set; }

    /// <summary>Text that explains the charge, for example "Monthly fee 2026-12".</summary>
    public string Description { get; set; }

    /// <summary>Amount to pay.</summary>
    public decimal Amount { get; set; }

    /// <summary>Last day to pay without being late.</summary>
    public DateTime DueDate { get; set; }

    /// <summary>"Pending" or "Paid".</summary>
    public string Status { get; set; }

    /// <summary>Day the payment was registered (only when it is Paid).</summary>
    public DateTime PaidDate { get; set; }
}
