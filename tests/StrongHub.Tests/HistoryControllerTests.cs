using StrongHub.Controllers;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Tests for the history screen of a member (routines, measurements and changes).</summary>
[TestClass]
public class HistoryControllerTests
{
    private readonly InMemoryRepository<Routine> _routines = new InMemoryRepository<Routine>();
    private readonly InMemoryRepository<Measurement> _measurements = new InMemoryRepository<Measurement>();
    private readonly InMemoryRepository<RoutineChange> _changes = new InMemoryRepository<RoutineChange>();
    private readonly Session _session = new Session();
    private readonly HistoryController _controller;

    /// <summary>Creates the controller with the member of id 1 logged in.</summary>
    public HistoryControllerTests()
    {
        BasicUser member = new BasicUser();
        member.Id = 1;
        member.Name = "Maria";
        member.Username = "maria";
        _session.CurrentUser = member;
        _controller = new HistoryController(_routines, _measurements, _changes, _session);
    }

    /// <summary>Adds a routine of the given member with the given dates.</summary>
    private void AddRoutine(int userId, string name, DateTime start, DateTime end)
    {
        Routine r = new Routine();
        r.UserId = userId;
        r.Name = name;
        r.StartDate = start;
        r.EndDate = end;
        _routines.Add(r);
    }

    /// <summary>Only the routines of the logged member appear, newest first, with the right status.</summary>
    [TestMethod]
    public void GetLatestRoutines_OnlyMine_NewestFirstWithStatus()
    {
        // Arrange
        AddRoutine(1, "Old", DateTime.Today.AddDays(-60), DateTime.Today.AddDays(-30));
        AddRoutine(1, "Current", DateTime.Today.AddDays(-5), DateTime.Today.AddDays(20));
        AddRoutine(1, "Next", DateTime.Today.AddDays(30), DateTime.Today.AddDays(60));
        AddRoutine(2, "Of another member", DateTime.Today, DateTime.Today.AddDays(10));

        // Act
        List<LatestRoutineRow> rows = _controller.GetLatestRoutines();

        // Assert
        Assert.AreEqual(3, rows.Count);
        Assert.AreEqual("Next", rows[0].Name);
        Assert.AreEqual("Upcoming", rows[0].Status);
        Assert.AreEqual("Active", rows[1].Status);
        Assert.AreEqual("Finished", rows[2].Status);
    }

    /// <summary>The list has at most 5 routines.</summary>
    [TestMethod]
    public void GetLatestRoutines_MoreThanFive_ReturnsFive()
    {
        // Arrange
        for (int i = 0; i < 7; i++)
        {
            AddRoutine(1, "Routine " + i, DateTime.Today.AddDays(-100 + i), DateTime.Today.AddDays(-80 + i));
        }

        // Act
        List<LatestRoutineRow> rows = _controller.GetLatestRoutines();

        // Assert
        Assert.AreEqual(5, rows.Count);
    }

    /// <summary>Only the routine that includes today is the current one.</summary>
    [TestMethod]
    public void GetCurrentRoutines_ReturnsOnlyActiveOne()
    {
        // Arrange
        AddRoutine(1, "Old", DateTime.Today.AddDays(-60), DateTime.Today.AddDays(-30));
        AddRoutine(1, "Current", DateTime.Today.AddDays(-5), DateTime.Today.AddDays(20));

        // Act
        List<Routine> current = _controller.GetCurrentRoutines();

        // Assert
        Assert.AreEqual(1, current.Count);
        Assert.AreEqual("Current", current[0].Name);
    }

    /// <summary>Without a member in the session, the lists are empty.</summary>
    [TestMethod]
    public void GetCurrentRoutines_NoMember_ReturnsEmptyList()
    {
        // Arrange
        _session.CurrentUser = new Trainer();

        // Act
        List<Routine> current = _controller.GetCurrentRoutines();

        // Assert
        Assert.AreEqual(0, current.Count);
        Assert.AreEqual(0, _controller.GetLatestRoutines().Count);
        Assert.AreEqual(0, _controller.GetMeasurements().Count);
        Assert.AreEqual(0, _controller.GetChanges().Count);
    }

    /// <summary>The measurements of the member appear newest first.</summary>
    [TestMethod]
    public void GetMeasurements_OnlyMine_NewestFirst()
    {
        // Arrange
        Measurement older = new Measurement();
        older.UserId = 1;
        older.Date = DateTime.Today.AddDays(-30);
        older.WeightKg = 80;
        _measurements.Add(older);
        Measurement newer = new Measurement();
        newer.UserId = 1;
        newer.Date = DateTime.Today;
        newer.WeightKg = 78;
        _measurements.Add(newer);
        Measurement other = new Measurement();
        other.UserId = 2;
        other.Date = DateTime.Today;
        _measurements.Add(other);

        // Act
        List<MeasurementRow> rows = _controller.GetMeasurements();

        // Assert
        Assert.AreEqual(2, rows.Count);
        Assert.AreEqual(78, rows[0].WeightKg);
        Assert.AreEqual(80, rows[1].WeightKg);
    }

    /// <summary>The weight changes of the member show the old and the new weight.</summary>
    [TestMethod]
    public void GetChanges_OnlyMine_ShowsOldAndNewWeight()
    {
        // Arrange
        RoutineChange mine = new RoutineChange();
        mine.UserId = 1;
        mine.Date = DateTime.Today;
        mine.ExerciseName = "Squat";
        mine.OldWeightKg = 40;
        mine.NewWeightKg = 50;
        _changes.Add(mine);
        RoutineChange other = new RoutineChange();
        other.UserId = 2;
        other.Date = DateTime.Today;
        _changes.Add(other);

        // Act
        List<ChangeRow> rows = _controller.GetChanges();

        // Assert
        Assert.AreEqual(1, rows.Count);
        Assert.AreEqual("Squat", rows[0].Exercise);
        Assert.AreEqual(40, rows[0].OldWeightKg);
        Assert.AreEqual(50, rows[0].NewWeightKg);
    }
}
