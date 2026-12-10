using StrongHub.Controllers;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Tests for the user maintenance of the administrator.</summary>
[TestClass]
public class UserAdminControllerTests
{
    private readonly InMemoryRepository<BasicUser> _users = new InMemoryRepository<BasicUser>();
    private readonly InMemoryRepository<Trainer> _trainers = new InMemoryRepository<Trainer>();
    private readonly Session _session = new Session();
    private readonly UserAdminController _controller;

    /// <summary>Creates a member "maria" and a trainer "coach". The administrator is logged in.</summary>
    public UserAdminControllerTests()
    {
        BasicUser maria = new BasicUser();
        maria.Name = "Maria";
        maria.Username = "maria";
        maria.Password = PasswordHasher.Hash("oldpass");
        _users.Add(maria);

        Trainer coach = new Trainer();
        coach.Name = "Coach";
        coach.Username = "coach";
        _trainers.Add(coach);

        _session.CurrentUser = new Admin();
        _controller = new UserAdminController(_users, _trainers, _session);
    }

    /// <summary>The list has the member and the trainer.</summary>
    [TestMethod]
    public void GetUsers_ReturnsMembersAndTrainers()
    {
        // Act
        int userCount = _controller.GetUsers().Count;

        // Assert
        Assert.AreEqual(2, userCount);
    }

    /// <summary>After a reset, the new password works and the old one does not.</summary>
    [TestMethod]
    public void ResetPassword_Member_ChangesHash()
    {
        // Act
        _controller.ResetPassword("maria", "newpass1");

        // Assert
        BasicUser maria = _users.GetById(1);
        Assert.IsTrue(PasswordHasher.Verify("newpass1", maria.Password));
        Assert.IsFalse(PasswordHasher.Verify("oldpass", maria.Password));
    }

    /// <summary>A trainer password can also be reset.</summary>
    [TestMethod]
    public void ResetPassword_Trainer_ChangesHash()
    {
        // Act
        _controller.ResetPassword("coach", "newpass1");

        // Assert
        Assert.IsTrue(PasswordHasher.Verify("newpass1", _trainers.GetById(1).Password));
    }

    /// <summary>A short password is rejected.</summary>
    [TestMethod]
    public void ResetPassword_Short_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.ResetPassword("maria", "123"));
    }

    /// <summary>An unknown user is rejected.</summary>
    [TestMethod]
    public void ResetPassword_UnknownUser_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.ResetPassword("nobody", "newpass1"));
    }

    /// <summary>A member can be deactivated and activated again.</summary>
    [TestMethod]
    public void SetActive_TogglesMember()
    {
        // Act
        _controller.SetActive("maria", false);

        // Assert
        Assert.IsFalse(_users.GetById(1).IsActive);

        // Act (second part: activate again)
        _controller.SetActive("maria", true);

        // Assert
        Assert.IsTrue(_users.GetById(1).IsActive);
    }

    /// <summary>A trainer can be deactivated.</summary>
    [TestMethod]
    public void SetActive_Trainer()
    {
        // Act
        _controller.SetActive("coach", false);

        // Assert
        Assert.IsFalse(_trainers.GetById(1).IsActive);
    }

    /// <summary>A member cannot use the maintenance.</summary>
    [TestMethod]
    public void GetUsers_AsMember_Throws()
    {
        // Arrange
        _session.CurrentUser = _users.GetById(1);

        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.GetUsers());
    }
}
