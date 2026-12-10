using StrongHub.Controllers;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Tests for statistics.</summary>
[TestClass]
public class StatisticsControllerTests
{
    private readonly InMemoryRepository<BasicUser> _users = new InMemoryRepository<BasicUser>();
    private readonly InMemoryRepository<Measurement> _measurements = new InMemoryRepository<Measurement>();
    private readonly InMemoryRepository<Visit> _visits = new InMemoryRepository<Visit>();
    private readonly Session _session = new Session();
    private readonly StatisticsController _controller;

    /// <summary>Creates a controller with two members. Maria is logged in.</summary>
    public StatisticsControllerTests()
    {
        BasicUser maria = new BasicUser();
        maria.Name = "Maria";
        maria.Username = "maria";
        _users.Add(maria);

        BasicUser juan = new BasicUser();
        juan.Name = "Juan";
        juan.Username = "juan";
        _users.Add(juan);

        _session.CurrentUser = maria;
        _controller = new StatisticsController(_users, _measurements, _visits, _session);
    }

    /// <summary>Adds a measurement (whole numbers only, to avoid decimal problems).</summary>
    private void AddMeasurement(int daysAgo, double weight)
    {
        Measurement m = new Measurement();
        m.UserId = 1;
        m.Date = DateTime.Today.AddDays(-daysAgo);
        m.WeightKg = weight;
        m.BodyFatPercent = 20;
        m.MuscleKg = 30;
        _measurements.Add(m);
    }

    /// <summary>Adds a visit of a member.</summary>
    private void AddVisit(int userId, int daysAgo)
    {
        Visit v = new Visit();
        v.UserId = userId;
        v.ClassName = "Yoga";
        v.Date = DateTime.Today.AddDays(-daysAgo);
        _visits.Add(v);
    }

    /// <summary>With two measurements the weight change is last - first.</summary>
    [TestMethod]
    public void GetEvolution_TwoMeasurements_ReturnsChange()
    {
        // Arrange
        AddMeasurement(20, 80);
        AddMeasurement(2, 76);

        // Act
        List<StatRow> rows = _controller.GetEvolution(DateTime.Today.AddDays(-30), DateTime.Today);

        // Assert
        Assert.AreEqual(3, rows.Count);
        Assert.AreEqual(-4, rows[0].Change);
    }

    /// <summary>With only one measurement an error is thrown.</summary>
    [TestMethod]
    public void GetEvolution_OneMeasurement_Throws()
    {
        // Arrange
        AddMeasurement(5, 80);

        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.GetEvolution(DateTime.Today.AddDays(-30), DateTime.Today));
    }

    /// <summary>The start date cannot be after the end date.</summary>
    [TestMethod]
    public void GetEvolution_StartAfterEnd_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.GetEvolution(DateTime.Today, DateTime.Today.AddDays(-5)));
    }

    /// <summary>The ranking puts the member with more visits first.</summary>
    [TestMethod]
    public void GetRanking_MostVisits_FirstIsJuan()
    {
        // Arrange
        AddVisit(2, 1);
        AddVisit(2, 2);
        AddVisit(1, 3);

        // Act
        List<RankingRow> rows = _controller.GetRanking(DateTime.Today.AddDays(-30), DateTime.Today, true);

        // Assert
        Assert.AreEqual("Juan", rows[0].Member);
        Assert.AreEqual(2, rows[0].Visits);
    }
}
