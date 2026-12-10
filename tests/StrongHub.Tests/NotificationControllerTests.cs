using StrongHub.Controllers;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Tests for the notifications and for the alerts that the trainer receives.</summary>
[TestClass]
public class NotificationControllerTests
{
    private readonly InMemoryRepository<Notification> _notifications = new InMemoryRepository<Notification>();
    private readonly InMemoryRepository<BasicUser> _users = new InMemoryRepository<BasicUser>();
    private readonly InMemoryRepository<Visit> _visits = new InMemoryRepository<Visit>();
    private readonly InMemoryRepository<Measurement> _measurements = new InMemoryRepository<Measurement>();
    private readonly Session _session = new Session();
    private readonly NotificationController _controller;

    /// <summary>Creates the controller, a trainer (id 1) logged in and a member (id 1) assigned to that trainer.</summary>
    public NotificationControllerTests()
    {
        Trainer trainer = new Trainer();
        trainer.Id = 1;
        trainer.Name = "Coach";
        trainer.Username = "coach";
        _session.CurrentUser = trainer;

        BasicUser member = new BasicUser();
        member.Name = "Maria";
        member.Username = "maria";
        member.TrainerId = 1;
        _users.Add(member);

        _controller = new NotificationController(_notifications, _users, _visits, _measurements, _session);
    }

    /// <summary>A user only sees their own notifications, newest first.</summary>
    [TestMethod]
    public void GetMyNotifications_OnlyMine()
    {
        // Arrange
        _controller.Add("coach", "Info", "For the coach");
        _controller.Add("maria", "Info", "For Maria");

        // Act
        List<NotificationRow> rows = _controller.GetMyNotifications();

        // Assert
        Assert.AreEqual(1, rows.Count);
        Assert.AreEqual("For the coach", rows[0].Message);
    }

    /// <summary>Without a user in the session there are no notifications.</summary>
    [TestMethod]
    public void GetMyNotifications_NoUser_ReturnsEmptyList()
    {
        // Arrange
        _controller.Add("coach", "Info", "Message");
        _session.CurrentUser = null;

        // Act
        List<NotificationRow> rows = _controller.GetMyNotifications();

        // Assert
        Assert.AreEqual(0, rows.Count);
    }

    /// <summary>A member without visits and without measurements creates 2 alerts for the trainer.</summary>
    [TestMethod]
    public void CreateTrainerAlerts_NoActivity_CreatesTwoAlerts()
    {
        // Act
        _controller.CreateTrainerAlerts();

        // Assert
        List<NotificationRow> rows = _controller.GetMyNotifications();
        Assert.AreEqual(2, rows.Count);
    }

    /// <summary>A member with a recent visit and a recent measurement creates no alerts.</summary>
    [TestMethod]
    public void CreateTrainerAlerts_RecentActivity_CreatesNoAlerts()
    {
        // Arrange
        Visit visit = new Visit();
        visit.UserId = 1;
        visit.Date = DateTime.Today;
        _visits.Add(visit);
        Measurement measurement = new Measurement();
        measurement.UserId = 1;
        measurement.Date = DateTime.Today;
        _measurements.Add(measurement);

        // Act
        _controller.CreateTrainerAlerts();

        // Assert
        Assert.AreEqual(0, _controller.GetMyNotifications().Count);
    }

    /// <summary>Running the alerts twice on the same day does not repeat them.</summary>
    [TestMethod]
    public void CreateTrainerAlerts_Twice_NoDuplicates()
    {
        // Arrange
        _controller.CreateTrainerAlerts();

        // Act
        _controller.CreateTrainerAlerts();

        // Assert
        Assert.AreEqual(2, _controller.GetMyNotifications().Count);
    }

    /// <summary>A member of another trainer does not create alerts.</summary>
    [TestMethod]
    public void CreateTrainerAlerts_MemberOfAnotherTrainer_IsIgnored()
    {
        // Arrange
        BasicUser member = _users.GetById(1);
        member.TrainerId = 99;
        _users.Update(member);

        // Act
        _controller.CreateTrainerAlerts();

        // Assert
        Assert.AreEqual(0, _controller.GetMyNotifications().Count);
    }

    /// <summary>A member who is logged in does not create trainer alerts.</summary>
    [TestMethod]
    public void CreateTrainerAlerts_AsMember_DoesNothing()
    {
        // Arrange
        _session.CurrentUser = _users.GetById(1);

        // Act
        _controller.CreateTrainerAlerts();

        // Assert
        Assert.AreEqual(0, _notifications.GetAll().Count);
    }
}
