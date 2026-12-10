namespace StrongHub.Models;

/// <summary>
/// The invoice that is created when a payment is registered.
/// </summary>
public class Invoice : IEntity
{
    /// <summary>Unique number of the invoice record.</summary>
    public int Id { get; set; }

    /// <summary>Payment that this invoice proves.</summary>
    public int PaymentId { get; set; }

    /// <summary>Member that paid.</summary>
    public int UserId { get; set; }

    /// <summary>Invoice number shown to the user, for example INV-00012.</summary>
    public string Number { get; set; }

    /// <summary>Name of the member when the invoice was made.</summary>
    public string MemberName { get; set; }

    /// <summary>What was paid.</summary>
    public string Description { get; set; }

    /// <summary>Amount paid.</summary>
    public decimal Amount { get; set; }

    /// <summary>Day the invoice was made.</summary>
    public DateTime IssueDate { get; set; }
}
