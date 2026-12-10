using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Tests for the BMI calculation.</summary>
[TestClass]
public class BasicUserTests
{
    /// <summary>70 kg and 1.75 m gives a BMI of 22.86.</summary>
    [TestMethod]
    public void CalculateBmi_ValidData_ReturnsRoundedValue()
    {
        // Act
        double bmi = BasicUser.CalculateBmi(70, 1.75);

        // Assert
        Assert.AreEqual(22.86, bmi);
    }

    /// <summary>A height of 0 is not valid, so the result is 0.</summary>
    [TestMethod]
    public void CalculateBmi_ZeroHeight_ReturnsZero()
    {
        // Act
        double result = BasicUser.CalculateBmi(70, 0);

        // Assert
        Assert.AreEqual(0, result);
    }

    /// <summary>A negative weight is not valid, so the result is 0.</summary>
    [TestMethod]
    public void CalculateBmi_NegativeWeight_ReturnsZero()
    {
        // Act
        double result = BasicUser.CalculateBmi(-5, 1.7);

        // Assert
        Assert.AreEqual(0, result);
    }
}
