using StrongHub.Controllers;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Tests for visits.</summary>
[TestClass]
public class VisitControllerTests
{
    private readonly InMemoryRepository<Visit> _visits = new InMemoryRepository<Visit>();
    private readonly InMemoryRepository<Notification> _notifications = new InMemoryRepository<Notification>();
    private readonly Session _session = new Session();
    private readonly VisitController _controller;

    /// <summary>Creates a controller with a logged member.</summary>
    public VisitControllerTests()
    {
        BasicUser member = new BasicUser();
        member.Id = 1;
        member.Name = "Maria";
        member.Username = "maria";
        _session.CurrentUser = member;

        NotificationController notificationController = new NotificationController(
            _notifications, new InMemoryRepository<BasicUser>(), _visits, new InMemoryRepository<Measurement>(), _session);
        _controller = new VisitController(_visits, notificationController, _session);
    }

    /// <summary>A valid visit is saved and the weekly count is 1.</summary>
    [TestMethod]
    public void RegisterVisit_Valid_Saves()
    {
        // Act
        int total = _controller.RegisterVisit("Yoga", DateTime.Today);

        // Assert
        Assert.AreEqual(1, total);
        Assert.AreEqual(1, _visits.GetAll().Count);
    }

    /// <summary>A future date is rejected.</summary>
    [TestMethod]
    public void RegisterVisit_FutureDate_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.RegisterVisit("Yoga", DateTime.Today.AddDays(1)));
    }

    /// <summary>The same class on the same day cannot be registered twice.</summary>
    [TestMethod]
    public void RegisterVisit_Duplicate_Throws()
    {
        // Arrange
        _controller.RegisterVisit("Yoga", DateTime.Today);

        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.RegisterVisit("Yoga", DateTime.Today));
    }

    /// <summary>The fifth visit of the week creates a "Rest" notification.</summary>
    [TestMethod]
    public void RegisterVisit_FifthVisit_CreatesRestNotification()
    {
        // Arrange: four visits in the week, which do not create the notification yet
        _controller.RegisterVisit("Yoga", DateTime.Today);
        _controller.RegisterVisit("Zumba", DateTime.Today);
        _controller.RegisterVisit("Spinning", DateTime.Today);
        _controller.RegisterVisit("Crossfit", DateTime.Today);
        int notificationsBefore = _notifications.GetAll().Count;

        // Act
        _controller.RegisterVisit("Open gym", DateTime.Today);

        // Assert
        Assert.AreEqual(0, notificationsBefore);
        Assert.AreEqual(1, _notifications.GetAll().Count);
        Assert.AreEqual("Rest", _notifications.GetAll()[0].Type);
    }
}
