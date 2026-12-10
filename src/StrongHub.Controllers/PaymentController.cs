using StrongHub.Data;
using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// Payments of the monthly fee. The administrator generates the charges, sends the
/// reminders and registers the payments (which creates the invoice).
/// Members can only see their own payments and invoices.
/// </summary>
public class PaymentController
{
    /// <summary>Days before the due date when the reminder is sent.</summary>
    public const int ReminderDays = 5;

    private readonly IRepository<Payment> _payments;
    private readonly IRepository<Invoice> _invoices;
    private readonly IRepository<BasicUser> _users;
    private readonly IRepository<Trainer> _trainers;
    private readonly NotificationController _notifications;
    private readonly Session _session;

    /// <summary>Creates the controller with the data it needs.</summary>
    public PaymentController(IRepository<Payment> payments, IRepository<Invoice> invoices, IRepository<BasicUser> users,
        IRepository<Trainer> trainers, NotificationController notifications, Session session)
    {
        _payments = payments;
        _invoices = invoices;
        _users = users;
        _trainers = trainers;
        _notifications = notifications;
        _session = session;
    }

    /// <summary>
    /// Creates one pending payment for every active member that does not have a payment
    /// in the month of the due date yet. Administrator only.
    /// </summary>
    /// <returns>How many payments were created.</returns>
    public int GenerateMonthlyCharges(DateTime dueDate)
    {
        CheckAdmin();
        List<Payment> existing = _payments.GetAll();
        int created = 0;

        foreach (BasicUser member in _users.GetAll())
        {
            if (!member.IsActive || HasPaymentInMonth(existing, member.Id, dueDate))
            {
                continue;
            }
            IFeeStrategy fee = ChooseFee(member);

            Payment payment = new Payment();
            payment.UserId = member.Id;
            payment.Description = fee.GetName() + " " + dueDate.ToString("yyyy-MM");
            payment.Amount = fee.GetMonthlyFee(member);
            payment.DueDate = dueDate.Date;
            payment.Status = "Pending";
            _payments.Add(payment);
            created++;
        }
        return created;
    }

    /// <summary>
    /// Sends a notification to each member whose pending payment is due in 5 days or less
    /// (or is already late). The same reminder is not sent twice on the same day.
    /// Administrator only.
    /// </summary>
    /// <returns>How many members were checked and have a reminder.</returns>
    public int SendReminders()
    {
        CheckAdmin();
        int total = 0;

        foreach (Payment p in _payments.GetAll())
        {
            if (p.Status != "Pending")
            {
                continue;
            }
            int daysLeft = (p.DueDate.Date - DateTime.Today).Days;
            if (daysLeft > ReminderDays)
            {
                continue;
            }
            BasicUser member = _users.GetById(p.UserId);
            if (member == null)
            {
                continue;
            }

            string message;
            if (daysLeft < 0)
            {
                message = "Your payment \"" + p.Description + "\" is late since " + p.DueDate.ToString("yyyy-MM-dd") + ".";
            }
            else
            {
                message = "Your payment \"" + p.Description + "\" is due in " + daysLeft + " day(s), on " + p.DueDate.ToString("yyyy-MM-dd") + ".";
            }
            _notifications.AddOnce(member.Username, "Payment", message);
            total++;
        }
        return total;
    }

    /// <summary>Marks a payment as paid and creates its invoice. Administrator only.</summary>
    public Invoice RegisterPayment(int paymentId)
    {
        CheckAdmin();
        Payment payment = _payments.GetById(paymentId);
        if (payment == null)
        {
            throw new ValidationException("The payment does not exist.");
        }
        if (payment.Status == "Paid")
        {
            throw new ValidationException("This payment is already paid.");
        }
        BasicUser member = _users.GetById(payment.UserId);

        payment.Status = "Paid";
        payment.PaidDate = DateTime.Today;
        _payments.Update(payment);

        Invoice invoice = new Invoice();
        invoice.PaymentId = payment.Id;
        invoice.UserId = payment.UserId;
        invoice.Number = "INV-" + payment.Id.ToString("D5");
        invoice.MemberName = member == null ? "(unknown)" : member.Name;
        invoice.Description = payment.Description;
        invoice.Amount = payment.Amount;
        invoice.IssueDate = DateTime.Today;
        _invoices.Add(invoice);
        return invoice;
    }

    /// <summary>All payments, with member names. Administrator only.</summary>
    public List<PaymentRow> GetAllRows()
    {
        CheckAdmin();
        List<PaymentRow> rows = new List<PaymentRow>();
        foreach (Payment p in _payments.GetAll())
        {
            rows.Add(CreateRow(p));
        }
        return rows;
    }

    /// <summary>Payments of the logged member.</summary>
    public List<PaymentRow> GetMyRows()
    {
        List<PaymentRow> rows = new List<PaymentRow>();
        BasicUser member = _session.GetMember();
        if (member == null)
        {
            return rows;
        }
        foreach (Payment p in _payments.GetAll())
        {
            if (p.UserId == member.Id)
            {
                rows.Add(CreateRow(p));
            }
        }
        return rows;
    }

    /// <summary>
    /// Returns the invoice of a payment. The administrator can see any invoice,
    /// a member only their own. Throws ValidationException if it does not exist or is not allowed.
    /// </summary>
    public Invoice GetInvoice(int paymentId)
    {
        foreach (Invoice i in _invoices.GetAll())
        {
            if (i.PaymentId != paymentId)
            {
                continue;
            }
            BasicUser member = _session.GetMember();
            if (_session.IsAdmin() || (member != null && member.Id == i.UserId))
            {
                return i;
            }
            throw new ValidationException("You cannot see this invoice.");
        }
        throw new ValidationException("This payment has no invoice yet.");
    }

    /// <summary>Chooses the fee: members with a personal trainer pay more.</summary>
    private IFeeStrategy ChooseFee(BasicUser member)
    {
        Trainer trainer = _trainers.GetById(member.TrainerId);
        if (trainer != null && trainer.Type == "Personal")
        {
            return new PersonalTrainerFee();
        }
        return new StandardFee();
    }

    /// <summary>True if the member already has a payment in the same year and month.</summary>
    private static bool HasPaymentInMonth(List<Payment> payments, int userId, DateTime date)
    {
        foreach (Payment p in payments)
        {
            if (p.UserId == userId && p.DueDate.Year == date.Year && p.DueDate.Month == date.Month)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>Builds one table row from a payment.</summary>
    private PaymentRow CreateRow(Payment p)
    {
        BasicUser member = _users.GetById(p.UserId);
        PaymentRow row = new PaymentRow();
        row.Id = p.Id;
        row.Member = member == null ? "(unknown)" : member.Name;
        row.Description = p.Description;
        row.Amount = p.Amount;
        row.DueDate = p.DueDate.ToString("yyyy-MM-dd");
        row.Status = p.Status;
        return row;
    }

    /// <summary>Throws if the logged user is not the administrator.</summary>
    private void CheckAdmin()
    {
        if (!_session.IsAdmin())
        {
            throw new ValidationException("Only the administrator can do this.");
        }
    }
}
