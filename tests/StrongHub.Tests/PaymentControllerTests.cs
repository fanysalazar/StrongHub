using Moq;
using StrongHub.Controllers;
using StrongHub.Data;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Tests for the payments (charges, reminders, payment registration and invoices).</summary>
[TestClass]
public class PaymentControllerTests
{
    private readonly InMemoryRepository<Payment> _payments = new InMemoryRepository<Payment>();
    private readonly InMemoryRepository<Invoice> _invoices = new InMemoryRepository<Invoice>();
    private readonly InMemoryRepository<BasicUser> _users = new InMemoryRepository<BasicUser>();
    private readonly InMemoryRepository<Trainer> _trainers = new InMemoryRepository<Trainer>();
    private readonly InMemoryRepository<Notification> _notifications = new InMemoryRepository<Notification>();
    private readonly Session _session = new Session();
    private readonly PaymentController _controller;

    /// <summary>
    /// Creates two members: "Maria" with a personal trainer and "Juan" without trainer.
    /// The administrator is logged in.
    /// </summary>
    public PaymentControllerTests()
    {
        Trainer personal = new Trainer();
        personal.Name = "Coach";
        personal.Username = "coach";
        personal.Type = "Personal";
        _trainers.Add(personal);

        BasicUser maria = new BasicUser();
        maria.Name = "Maria";
        maria.Username = "maria";
        maria.TrainerId = 1;
        _users.Add(maria);

        BasicUser juan = new BasicUser();
        juan.Name = "Juan";
        juan.Username = "juan";
        _users.Add(juan);

        _session.CurrentUser = new Admin();

        NotificationController notifications = new NotificationController(
            _notifications, _users, new InMemoryRepository<Visit>(), new InMemoryRepository<Measurement>(), _session);
        _controller = new PaymentController(_payments, _invoices, _users, _trainers, notifications, _session);
    }

    /// <summary>One payment is created for each active member, with the amount of the right fee.</summary>
    [TestMethod]
    public void GenerateMonthlyCharges_CreatesOnePerMember()
    {
        // Act
        int created = _controller.GenerateMonthlyCharges(DateTime.Today.AddDays(10));

        // Assert
        Assert.AreEqual(2, created);
        Assert.AreEqual(35000m, _payments.GetById(1).Amount); // Maria has a personal trainer
        Assert.AreEqual(25000m, _payments.GetById(2).Amount); // Juan pays the standard fee
    }

    /// <summary>Running the generation twice in the same month does not repeat the charges.</summary>
    [TestMethod]
    public void GenerateMonthlyCharges_SameMonthTwice_NoDuplicates()
    {
        // Arrange
        DateTime due = DateTime.Today.AddDays(10);

        // Act
        _controller.GenerateMonthlyCharges(due);
        int secondRun = _controller.GenerateMonthlyCharges(due);

        // Assert
        Assert.AreEqual(0, secondRun);
    }

    /// <summary>A deactivated member is not charged.</summary>
    [TestMethod]
    public void GenerateMonthlyCharges_InactiveMember_IsSkipped()
    {
        // Arrange
        BasicUser juan = _users.GetById(2);
        juan.IsActive = false;
        _users.Update(juan);

        // Act
        int created = _controller.GenerateMonthlyCharges(DateTime.Today.AddDays(10));

        // Assert
        Assert.AreEqual(1, created);
    }

    /// <summary>A member cannot generate charges.</summary>
    [TestMethod]
    public void GenerateMonthlyCharges_AsMember_Throws()
    {
        // Arrange
        _session.CurrentUser = _users.GetById(1);

        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.GenerateMonthlyCharges(DateTime.Today));
    }

    /// <summary>A payment due in 3 days creates a reminder; one due in 20 days does not.</summary>
    [TestMethod]
    public void SendReminders_OnlyNearPayments()
    {
        // Arrange
        AddPayment(1, DateTime.Today.AddDays(3));
        AddPayment(2, DateTime.Today.AddDays(20));

        // Act
        int sent = _controller.SendReminders();

        // Assert
        Assert.AreEqual(1, sent);
        Assert.AreEqual(1, _notifications.GetAll().Count);
        Assert.AreEqual("maria", _notifications.GetAll()[0].Username);
    }

    /// <summary>Sending the reminders twice on the same day does not repeat the notification.</summary>
    [TestMethod]
    public void SendReminders_Twice_NoDuplicateNotification()
    {
        // Arrange
        AddPayment(1, DateTime.Today.AddDays(3));
        _controller.SendReminders();

        // Act
        _controller.SendReminders();

        // Assert
        Assert.AreEqual(1, _notifications.GetAll().Count);
    }

    /// <summary>Registering a payment marks it as paid and creates the invoice.</summary>
    [TestMethod]
    public void RegisterPayment_CreatesInvoice()
    {
        // Arrange
        AddPayment(1, DateTime.Today.AddDays(3));

        // Act
        Invoice invoice = _controller.RegisterPayment(1);

        // Assert
        Assert.AreEqual("Paid", _payments.GetById(1).Status);
        Assert.AreEqual("INV-00001", invoice.Number);
        Assert.AreEqual("Maria", invoice.MemberName);
    }

    /// <summary>The same payment cannot be paid twice.</summary>
    [TestMethod]
    public void RegisterPayment_Twice_Throws()
    {
        // Arrange
        AddPayment(1, DateTime.Today.AddDays(3));
        _controller.RegisterPayment(1);

        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.RegisterPayment(1));
    }

    /// <summary>A member sees their invoice, but not the invoice of another member.</summary>
    [TestMethod]
    public void GetInvoice_OnlyOwner()
    {
        // Arrange
        AddPayment(1, DateTime.Today.AddDays(3));
        _controller.RegisterPayment(1);
        _session.CurrentUser = _users.GetById(1);

        // Act
        Invoice ownInvoice = _controller.GetInvoice(1);

        // Assert
        Assert.AreEqual("INV-00001", ownInvoice.Number);

        // Arrange (second part: another member tries to see it)
        _session.CurrentUser = _users.GetById(2);

        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.GetInvoice(1));
    }

    /// <summary>A member only sees their own payments.</summary>
    [TestMethod]
    public void GetMyRows_OnlyOwnPayments()
    {
        // Arrange
        AddPayment(1, DateTime.Today.AddDays(3));
        AddPayment(2, DateTime.Today.AddDays(3));
        _session.CurrentUser = _users.GetById(1);

        // Act
        int rowCount = _controller.GetMyRows().Count;

        // Assert
        Assert.AreEqual(1, rowCount);
    }

    /// <summary>
    /// Test with a mock: the controller must call Add on the payments repository
    /// once for each member that has to be charged.
    /// </summary>
    [TestMethod]
    public void GenerateMonthlyCharges_CallsAddForEachMember_Mock()
    {
        // Arrange
        Mock<IRepository<Payment>> paymentsMock = new Mock<IRepository<Payment>>();
        paymentsMock.Setup(r => r.GetAll()).Returns(new List<Payment>());
        NotificationController notifications = new NotificationController(
            _notifications, _users, new InMemoryRepository<Visit>(), new InMemoryRepository<Measurement>(), _session);
        PaymentController controller = new PaymentController(paymentsMock.Object, _invoices, _users, _trainers, notifications, _session);

        // Act
        controller.GenerateMonthlyCharges(DateTime.Today.AddDays(10));

        // Assert
        paymentsMock.Verify(r => r.Add(It.IsAny<Payment>()), Times.Exactly(2));
    }

    /// <summary>Adds a pending payment for a member.</summary>
    private void AddPayment(int userId, DateTime dueDate)
    {
        Payment p = new Payment();
        p.UserId = userId;
        p.Description = "Monthly fee";
        p.Amount = 25000m;
        p.DueDate = dueDate;
        p.Status = "Pending";
        _payments.Add(p);
    }
}
