using StrongHub.Controllers;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Tests for badges.</summary>
[TestClass]
public class BadgeControllerTests
{
    private readonly InMemoryRepository<Badge> _badges = new InMemoryRepository<Badge>();
    private readonly InMemoryRepository<BasicUser> _users = new InMemoryRepository<BasicUser>();
    private readonly InMemoryRepository<Visit> _visits = new InMemoryRepository<Visit>();
    private readonly InMemoryRepository<Measurement> _measurements = new InMemoryRepository<Measurement>();
    private readonly Session _session = new Session();
    private readonly BadgeController _controller;

    /// <summary>Creates a controller and one member with goals (muscle 40 kg, body fat 15%).</summary>
    public BadgeControllerTests()
    {
        BasicUser member = new BasicUser();
        member.Name = "Maria";
        member.Username = "maria";
        member.GoalMuscleKg = 40;
        member.GoalBodyFatPercent = 15;
        _users.Add(member);
        _controller = new BadgeController(_badges, _users, _visits, _measurements, _session);
    }

    /// <summary>Adds a measurement of the member for today.</summary>
    private void AddMeasurement(double muscle, double fat)
    {
        Measurement m = new Measurement();
        m.UserId = 1;
        m.Date = DateTime.Today;
        m.WeightKg = 70;
        m.MuscleKg = muscle;
        m.BodyFatPercent = fat;
        _measurements.Add(m);
    }

    /// <summary>Reaching both goals gives 2 badges, and checking again gives none.</summary>
    [TestMethod]
    public void CheckAchievements_GoalsReached_GivesBadgesOnce()
    {
        // Arrange
        _session.CurrentUser = _users.GetById(1);
        AddMeasurement(41, 14);

        // Act
        int firstCheck = _controller.CheckAchievements();
        int secondCheck = _controller.CheckAchievements();

        // Assert
        Assert.AreEqual(2, firstCheck);
        Assert.AreEqual(0, secondCheck);
    }

    /// <summary>6 visits in the last 30 days give the "Regular visitor" badge.</summary>
    [TestMethod]
    public void CheckAchievements_SixVisits_GivesRegularVisitor()
    {
        // Arrange
        _session.CurrentUser = _users.GetById(1);
        for (int i = 0; i < 6; i++)
        {
            Visit v = new Visit();
            v.UserId = 1;
            v.ClassName = "Yoga";
            v.Date = DateTime.Today.AddDays(-i);
            _visits.Add(v);
        }

        // Act
        int result = _controller.CheckAchievements();

        // Assert
        Assert.AreEqual(1, result);
        Assert.AreEqual("Regular visitor", _badges.GetAll()[0].Name);
    }

    /// <summary>A member without visits and without measurements gets 2 shame badges.</summary>
    [TestMethod]
    public void AssignShameBadges_NoActivity_GivesBadges()
    {
        // Arrange
        Trainer trainer = new Trainer();
        _session.CurrentUser = trainer;

        // Act
        int created = _controller.AssignShameBadges(DateTime.Today.AddDays(-30), DateTime.Today);

        // Assert
        Assert.AreEqual(2, created); // "Fewest visits" and "No progress registered"
    }

    /// <summary>Running the same period twice does not repeat the badges.</summary>
    [TestMethod]
    public void AssignShameBadges_SamePeriodTwice_NoDuplicates()
    {
        // Arrange
        _session.CurrentUser = new Trainer();

        // Act
        _controller.AssignShameBadges(DateTime.Today.AddDays(-30), DateTime.Today);
        int secondRun = _controller.AssignShameBadges(DateTime.Today.AddDays(-30), DateTime.Today);

        // Assert
        Assert.AreEqual(0, secondRun);
    }

    /// <summary>Members cannot give shame badges.</summary>
    [TestMethod]
    public void AssignShameBadges_AsMember_Throws()
    {
        // Arrange
        _session.CurrentUser = _users.GetById(1);

        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.AssignShameBadges(DateTime.Today.AddDays(-30), DateTime.Today));
    }

    /// <summary>The member sees their own badges as rows, and the trainer sees the shame badges with the member name.</summary>
    [TestMethod]
    public void GetMyBadges_AndShameRows_ReturnRows()
    {
        // Arrange
        _session.CurrentUser = new Trainer();
        _controller.AssignShameBadges(DateTime.Today.AddDays(-30), DateTime.Today);
        _session.CurrentUser = _users.GetById(1);

        // Act
        List<BadgeRow> mine = _controller.GetMyBadges();
        List<ShameRow> shame = _controller.GetShameRows();

        // Assert
        Assert.AreEqual(2, mine.Count);
        Assert.AreEqual("Shame", mine[0].Type);
        Assert.AreEqual(2, shame.Count);
        Assert.AreEqual("Maria", shame[0].Member);
    }
}
