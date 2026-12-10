using StrongHub.Controllers;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Tests for the register of new members.</summary>
[TestClass]
public class RegisterControllerTests
{
    private readonly InMemoryRepository<BasicUser> _users = new InMemoryRepository<BasicUser>();
    private readonly InMemoryRepository<Trainer> _trainers = new InMemoryRepository<Trainer>();
    private readonly InMemoryRepository<Admin> _admins = new InMemoryRepository<Admin>();

    /// <summary>Creates the controller with empty repositories.</summary>
    private RegisterController CreateController()
    {
        return new RegisterController(_users, _trainers, _admins);
    }

    /// <summary>Valid data creates a member with BMI and saves it.</summary>
    [TestMethod]
    public void Register_ValidData_SavesMember()
    {
        // Act
        BasicUser user = CreateController().Register("Ana Mora", "anamora", "secret1", "25", "70", "1.75");

        // Assert
        Assert.AreEqual(1, _users.GetAll().Count);
        Assert.AreEqual(22.86, user.Bmi);
    }

    /// <summary>A decimal with comma is accepted.</summary>
    [TestMethod]
    public void Register_CommaDecimal_IsAccepted()
    {
        // Act
        BasicUser user = CreateController().Register("Ana Mora", "anamora", "secret1", "25", "70", "1,75");

        // Assert
        Assert.AreEqual(1.75, user.HeightM);
    }

    /// <summary>The password is saved as a hash, never as plain text.</summary>
    [TestMethod]
    public void Register_SavesHashedPassword()
    {
        // Act
        BasicUser user = CreateController().Register("Ana Mora", "anamora", "secret1", "25", "70", "1.75");

        // Assert
        Assert.AreNotEqual("secret1", user.Password);
        Assert.IsTrue(PasswordHasher.Verify("secret1", user.Password));
    }

    /// <summary>A password shorter than 6 characters is rejected.</summary>
    [TestMethod]
    public void Register_ShortPassword_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => CreateController().Register("Ana Mora", "anamora", "123", "25", "70", "1.75"));
    }

    /// <summary>A username shorter than 3 characters is rejected.</summary>
    [TestMethod]
    public void Register_ShortUsername_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => CreateController().Register("Ana", "ab", "secret1", "25", "70", "1.75"));
    }

    /// <summary>The same username cannot be used twice.</summary>
    [TestMethod]
    public void Register_RepeatedUsername_Throws()
    {
        // Arrange
        CreateController().Register("Ana Mora", "anamora", "secret1", "25", "70", "1.75");

        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => CreateController().Register("Other", "ANAMORA", "secret1", "30", "80", "1.80"));
    }

    /// <summary>An age out of the range 10-100 is rejected.</summary>
    [TestMethod]
    public void Register_InvalidAge_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => CreateController().Register("Ana Mora", "anamora", "secret1", "5", "70", "1.75"));
    }

    /// <summary>A weight that is not a number is rejected.</summary>
    [TestMethod]
    public void Register_WeightNotNumber_Throws()
    {
        // Act & Assert
        Assert.ThrowsExactly<ValidationException>(() => CreateController().Register("Ana Mora", "anamora", "secret1", "25", "abc", "1.75"));
    }
}
