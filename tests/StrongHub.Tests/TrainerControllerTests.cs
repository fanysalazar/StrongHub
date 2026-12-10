using StrongHub.Controllers;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Tests for the list of trainers and for choosing a trainer.</summary>
[TestClass]
public class TrainerControllerTests
{
    private readonly InMemoryRepository<Trainer> _trainers = new InMemoryRepository<Trainer>();
    private readonly InMemoryRepository<BasicUser> _users = new InMemoryRepository<BasicUser>();
    private readonly Session _session = new Session();
    private readonly TrainerController _controller;

    /// <summary>Creates a personal trainer, a gym trainer and a member who is logged in.</summary>
    public TrainerControllerTests()
    {
        Trainer personal = new Trainer();
        personal.Name = "Ana";
        personal.Type = "Personal";
        _trainers.Add(personal);
        Trainer gym = new Trainer();
        gym.Name = "Luis";
        gym.Type = "Gym";
        _trainers.Add(gym);

        BasicUser member = new BasicUser();
        member.Name = "Maria";
        member.Username = "maria";
        _users.Add(member);
        _session.CurrentUser = member;

        _controller = new TrainerController(_trainers, _users, _session);
    }

    /// <summary>The filter "All" returns every trainer.</summary>
    [TestMethod]
    public void GetTrainers_All_ReturnsEveryTrainer()
    {
        // Act
        List<TrainerRow> rows = _controller.GetTrainers("All");

        // Assert
        Assert.AreEqual(2, rows.Count);
    }

    /// <summary>The filter "Personal" returns only personal trainers.</summary>
    [TestMethod]
    public void GetTrainers_Personal_ReturnsOnlyPersonal()
    {
        // Act
        List<TrainerRow> rows = _controller.GetTrainers("Personal");

        // Assert
        Assert.AreEqual(1, rows.Count);
        Assert.AreEqual("Ana", rows[0].Name);
    }

    /// <summary>A member can choose a trainer and the choice is saved.</summary>
    [TestMethod]
    public void AssignTrainer_Valid_SavesTrainerAndText()
    {
        // Act
        _controller.AssignTrainer(2);

        // Assert
        Assert.AreEqual(2, _users.GetById(1).TrainerId);
        Assert.AreEqual("Your trainer: Luis (Gym)", _controller.GetCurrentTrainerText());
    }

    /// <summary>A trainer that does not exist is rejected.</summary>
    [TestMethod]
    public void AssignTrainer_UnknownTrainer_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.AssignTrainer(99));
    }

    /// <summary>A trainer cannot choose a trainer.</summary>
    [TestMethod]
    public void AssignTrainer_AsTrainer_Throws()
    {
        // Arrange
        _session.CurrentUser = _trainers.GetById(1);

        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.AssignTrainer(2));
    }

    /// <summary>A member without trainer sees the message "You have no trainer yet."</summary>
    [TestMethod]
    public void GetCurrentTrainerText_NoTrainer_SaysSo()
    {
        // Act
        string text = _controller.GetCurrentTrainerText();

        // Assert
        Assert.AreEqual("You have no trainer yet.", text);
    }
}
