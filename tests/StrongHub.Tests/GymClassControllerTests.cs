using StrongHub.Controllers;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Tests for the list of gym classes (the controller is static, so it is called by its class name).</summary>
[TestClass]
public class GymClassControllerTests
{
    /// <summary>The gym offers 5 classes and each one has a name, a description and a duration.</summary>
    [TestMethod]
    public void GetClasses_ReturnsFiveCompleteClasses()
    {
        // Act
        List<GymClass> classes = GymClassController.GetClasses();

        // Assert
        Assert.AreEqual(5, classes.Count);
        foreach (GymClass c in classes)
        {
            Assert.IsFalse(string.IsNullOrEmpty(c.Name));
            Assert.IsFalse(string.IsNullOrEmpty(c.Description));
            Assert.IsTrue(c.DurationMinutes > 0);
        }
    }

    /// <summary>The names list contains the class "Yoga".</summary>
    [TestMethod]
    public void GetClassNames_ContainsYoga()
    {
        // Act
        List<string> names = GymClassController.GetClassNames();

        // Assert
        Assert.AreEqual(5, names.Count);
        Assert.IsTrue(names.Contains("Yoga"));
    }
}
