using StrongHub.Controllers;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Tests for routines.</summary>
[TestClass]
public class RoutineControllerTests
{
    private readonly InMemoryRepository<Routine> _routines = new InMemoryRepository<Routine>();
    private readonly InMemoryRepository<RoutineChange> _changes = new InMemoryRepository<RoutineChange>();
    private readonly InMemoryRepository<BasicUser> _users = new InMemoryRepository<BasicUser>();
    private readonly InMemoryRepository<Notification> _notifications = new InMemoryRepository<Notification>();
    private readonly Session _session = new Session();
    private readonly RoutineController _controller;

    /// <summary>Creates a controller with one member and a logged trainer.</summary>
    public RoutineControllerTests()
    {
        BasicUser member = new BasicUser();
        member.Name = "Maria";
        member.Username = "maria";
        _users.Add(member);

        Trainer trainer = new Trainer();
        trainer.Id = 50;
        trainer.Name = "Coach";
        trainer.Username = "coach";
        _session.CurrentUser = trainer;

        NotificationController notificationController = new NotificationController(
            _notifications, _users, new InMemoryRepository<Visit>(), new InMemoryRepository<Measurement>(), _session);
        _controller = new RoutineController(_routines, _changes, _users, notificationController, _session);
    }

    /// <summary>Makes a list with one exercise.</summary>
    private static List<Exercise> OneExercise(double weight)
    {
        List<Exercise> list = new List<Exercise>();
        list.Add(RoutineController.CreateExercise("Squat", "3", "10", weight.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        return list;
    }

    /// <summary>A valid routine is saved and the member gets a notification.</summary>
    [TestMethod]
    public void AddRoutine_Valid_SavesAndNotifies()
    {
        // Act
        _controller.AddRoutine(1, "Legs day", DateTime.Today, DateTime.Today.AddDays(7), OneExercise(40));

        // Assert
        Assert.AreEqual(1, _routines.GetAll().Count);
        Assert.AreEqual(1, _notifications.GetAll().Count);
    }

    /// <summary>A member cannot create routines.</summary>
    [TestMethod]
    public void AddRoutine_AsMember_Throws()
    {
        // Arrange
        _session.CurrentUser = _users.GetById(1);

        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() =>
            _controller.AddRoutine(1, "Legs day", DateTime.Today, DateTime.Today.AddDays(7), OneExercise(40)));
    }

    /// <summary>A start date after the end date is rejected.</summary>
    [TestMethod]
    public void AddRoutine_StartAfterEnd_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() =>
            _controller.AddRoutine(1, "Legs day", DateTime.Today.AddDays(5), DateTime.Today, OneExercise(40)));
    }

    /// <summary>A routine without exercises is rejected.</summary>
    [TestMethod]
    public void AddRoutine_NoExercises_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() =>
            _controller.AddRoutine(1, "Legs day", DateTime.Today, DateTime.Today.AddDays(7), new List<Exercise>()));
    }

    /// <summary>Sets out of range are rejected.</summary>
    [TestMethod]
    public void CreateExercise_InvalidSets_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => RoutineController.CreateExercise("Squat", "50", "10", "40"));
    }

    /// <summary>Changing the weight of an exercise saves one routine change.</summary>
    [TestMethod]
    public void UpdateRoutine_WeightChanged_SavesChange()
    {
        // Arrange
        _controller.AddRoutine(1, "Legs day", DateTime.Today, DateTime.Today.AddDays(7), OneExercise(40));

        // Act
        _controller.UpdateRoutine(1, "Legs day", DateTime.Today, DateTime.Today.AddDays(7), OneExercise(50));

        // Assert
        Assert.AreEqual(1, _changes.GetAll().Count);
        Assert.AreEqual(40, _changes.GetAll()[0].OldWeightKg);
        Assert.AreEqual(50, _changes.GetAll()[0].NewWeightKg);
    }

    /// <summary>Deleting removes the routine.</summary>
    [TestMethod]
    public void DeleteRoutine_RemovesIt()
    {
        // Arrange
        _controller.AddRoutine(1, "Legs day", DateTime.Today, DateTime.Today.AddDays(7), OneExercise(40));

        // Act
        _controller.DeleteRoutine(1);

        // Assert
        Assert.AreEqual(0, _routines.GetAll().Count);
    }
}
