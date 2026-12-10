using StrongHub.Data;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Tests for the repository that saves to a JSON file.</summary>
[TestClass]
public class JsonRepositoryTests
{
    /// <summary>Returns a path of a temporary file that does not exist yet.</summary>
    private static string NewTempFile()
    {
        return Path.Combine(Path.GetTempPath(), "stronghub_" + Guid.NewGuid() + ".json");
    }

    /// <summary>Makes a trainer object.</summary>
    private static Trainer NewTrainer(string name)
    {
        Trainer t = new Trainer();
        t.Name = name;
        t.Username = name.ToLower();
        t.Type = "Gym";
        return t;
    }

    /// <summary>Added records receive ids 1, 2 and are saved to the file.</summary>
    [TestMethod]
    public void Add_AssignsIdsAndSaves()
    {
        // Arrange
        string file = NewTempFile();
        JsonRepository<Trainer> repo = new JsonRepository<Trainer>(file);

        // Act
        repo.Add(NewTrainer("Ana"));
        repo.Add(NewTrainer("Luis"));

        // Assert
        Assert.AreEqual(2, repo.GetById(2).Id);
        Assert.IsTrue(File.Exists(file));
        File.Delete(file);
    }

    /// <summary>A new repository on the same file reads what was saved.</summary>
    [TestMethod]
    public void NewRepository_ReadsSavedData()
    {
        // Arrange
        string file = NewTempFile();
        new JsonRepository<Trainer>(file).Add(NewTrainer("Ana"));

        // Act
        JsonRepository<Trainer> second = new JsonRepository<Trainer>(file);

        // Assert
        Assert.AreEqual(1, second.GetAll().Count);
        Assert.AreEqual("Ana", second.GetById(1).Name);
        File.Delete(file);
    }

    /// <summary>Deleting a record that does not exist throws.</summary>
    [TestMethod]
    public void Delete_Missing_Throws()
    {
        // Arrange
        JsonRepository<Trainer> repo = new JsonRepository<Trainer>(NewTempFile());

        // Act & Assert
        Assert.ThrowsExactly<DataAccessException>(() => repo.Delete(99));
    }

    /// <summary>A file with broken JSON throws a DataAccessException.</summary>
    [TestMethod]
    public void BrokenFile_Throws()
    {
        // Arrange
        string file = NewTempFile();
        File.WriteAllText(file, "this is not json");

        // Act & Assert
        Assert.ThrowsExactly<DataAccessException>(() => new JsonRepository<Trainer>(file));
        File.Delete(file);
    }

    /// <summary>The visit class name is read from the "gymClass" field of the file.</summary>
    [TestMethod]
    public void Visit_ReadsGymClassField()
    {
        // Arrange
        string file = NewTempFile();
        File.WriteAllText(file, "[{\"id\":1,\"userId\":2,\"gymClass\":\"Yoga\",\"date\":\"2026-08-28\"}]");

        // Act
        JsonRepository<Visit> repo = new JsonRepository<Visit>(file);

        // Assert
        Assert.AreEqual("Yoga", repo.GetById(1).ClassName);
        File.Delete(file);
    }
}
