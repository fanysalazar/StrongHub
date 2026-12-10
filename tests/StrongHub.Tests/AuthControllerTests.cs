using Moq;
using StrongHub.Controllers;
using StrongHub.Data;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>
/// Tests for the login. The repositories are mocks (Moq): fake objects that answer
/// what the test tells them, so no database is needed.
/// </summary>
[TestClass]
public class AuthControllerTests
{
    private readonly Session _session = new Session();
    private readonly AuthController _controller;
    private readonly BasicUser _member = new BasicUser();

    /// <summary>Creates a controller with a member "maria", a trainer "coach" and the "admin".</summary>
    public AuthControllerTests()
    {
        _member.Id = 1;
        _member.Name = "Maria";
        _member.Username = "maria";
        _member.Password = PasswordHasher.Hash("secret1");

        Trainer trainer = new Trainer();
        trainer.Name = "Coach";
        trainer.Username = "coach";
        trainer.Password = PasswordHasher.Hash("secret1");

        Admin admin = new Admin();
        admin.Name = "Administrator";
        admin.Username = "admin";
        admin.Password = PasswordHasher.Hash("secret1");

        Mock<IRepository<BasicUser>> users = new Mock<IRepository<BasicUser>>();
        users.Setup(r => r.GetAll()).Returns(new List<BasicUser> { _member });
        Mock<IRepository<Trainer>> trainers = new Mock<IRepository<Trainer>>();
        trainers.Setup(r => r.GetAll()).Returns(new List<Trainer> { trainer });
        Mock<IRepository<Admin>> admins = new Mock<IRepository<Admin>>();
        admins.Setup(r => r.GetAll()).Returns(new List<Admin> { admin });

        _controller = new AuthController(users.Object, trainers.Object, admins.Object, _session);
    }

    /// <summary>A member with the right password starts a member session.</summary>
    [TestMethod]
    public void Login_Member_StartsSession()
    {
        // Act
        _controller.Login("MARIA", "secret1");

        // Assert
        Assert.IsNotNull(_session.GetMember());
        Assert.IsFalse(_session.IsTrainer());
    }

    /// <summary>A trainer starts a trainer session.</summary>
    [TestMethod]
    public void Login_Trainer_StartsSession()
    {
        // Act
        _controller.Login("coach", "secret1");

        // Assert
        Assert.IsTrue(_session.IsTrainer());
    }

    /// <summary>The administrator starts an admin session.</summary>
    [TestMethod]
    public void Login_Admin_StartsSession()
    {
        // Act
        _controller.Login("admin", "secret1");

        // Assert
        Assert.IsTrue(_session.IsAdmin());
    }

    /// <summary>A wrong password is rejected and nobody is logged.</summary>
    [TestMethod]
    public void Login_WrongPassword_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.Login("maria", "wrong"));
        Assert.IsNull(_session.CurrentUser);
    }

    /// <summary>An unknown username is rejected.</summary>
    [TestMethod]
    public void Login_UnknownUser_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.Login("nobody", "secret1"));
    }

    /// <summary>Empty fields are rejected.</summary>
    [TestMethod]
    public void Login_Empty_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.Login("  ", ""));
    }

    /// <summary>A deactivated user cannot log in even with the right password.</summary>
    [TestMethod]
    public void Login_DeactivatedUser_Throws()
    {
        // Arrange
        _member.IsActive = false;

        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => _controller.Login("maria", "secret1"));
    }
}
