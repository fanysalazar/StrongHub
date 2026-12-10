using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StrongHub.Data;
using StrongHub.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StrongHub.Tests;

/// <summary>Creates a SQLite database in memory (it disappears when the test ends).</summary>
public sealed class TestDbFactory : IDbContextFactory<StrongHubContext>, IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<StrongHubContext> _options;

    /// <summary>Opens the connection and creates the tables.</summary>
    public TestDbFactory()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _options = new DbContextOptionsBuilder<StrongHubContext>().UseSqlite(_connection).Options;
        using (StrongHubContext context = new StrongHubContext(_options))
        {
            context.Database.EnsureCreated();
        }
    }

    /// <summary>Gives a new context that uses the same in-memory database.</summary>
    public StrongHubContext CreateDbContext()
    {
        return new StrongHubContext(_options);
    }

    /// <summary>Closes the connection.</summary>
    public void Dispose()
    {
        _connection.Dispose();
    }
}

/// <summary>Tests for the repositories that use the SQLite database.</summary>
[TestClass]
public class EfRepositoryTests
{
    private readonly TestDbFactory _factory = new TestDbFactory();

    /// <summary>Closes the database after each test.</summary>
    [TestCleanup]
    public void Cleanup()
    {
        _factory.Dispose();
    }

    /// <summary>The database gives new ids and the records can be read back.</summary>
    [TestMethod]
    public void Add_GivesIdAndCanBeRead()
    {
        // Arrange
        EfRepository<Trainer> repo = new EfRepository<Trainer>(_factory);
        Trainer t = new Trainer();
        t.Name = "Ana";
        t.Username = "ana";
        t.Type = "Gym";

        // Act
        repo.Add(t);

        // Assert
        Assert.IsTrue(t.Id > 0);
        Assert.AreEqual("Ana", repo.GetById(t.Id).Name);
        Assert.AreEqual(1, repo.GetAll().Count);
    }

    /// <summary>Update changes the saved record.</summary>
    [TestMethod]
    public void Update_ChangesRecord()
    {
        // Arrange
        EfRepository<Trainer> repo = new EfRepository<Trainer>(_factory);
        Trainer t = new Trainer();
        t.Name = "Ana";
        t.Username = "ana";
        repo.Add(t);
        t.Name = "Ana Maria";

        // Act
        repo.Update(t);

        // Assert
        Assert.AreEqual("Ana Maria", repo.GetById(t.Id).Name);
    }

    /// <summary>Delete removes the record, and deleting a missing record throws.</summary>
    [TestMethod]
    public void Delete_RemovesAndMissingThrows()
    {
        // Arrange
        EfRepository<Trainer> repo = new EfRepository<Trainer>(_factory);
        Trainer t = new Trainer();
        t.Name = "Ana";
        t.Username = "ana";
        repo.Add(t);

        // Act
        repo.Delete(t.Id);

        // Assert
        Assert.AreEqual(0, repo.GetAll().Count);
        Assert.ThrowsExactly<DataAccessException>(() => repo.Delete(99));
    }

    /// <summary>A routine is saved with its exercises (two tables).</summary>
    [TestMethod]
    public void Routine_IsSavedWithExercises()
    {
        // Arrange
        RoutineRepository repo = new RoutineRepository(_factory);
        repo.Add(NewRoutine(40));

        // Act
        Routine saved = repo.GetAll()[0];

        // Assert
        Assert.AreEqual(1, saved.Exercises.Count);
        Assert.AreEqual(40, saved.Exercises[0].WeightKg);
    }

    /// <summary>Updating a routine replaces its exercises: no old exercise stays in the table.</summary>
    [TestMethod]
    public void Routine_Update_ReplacesExercises()
    {
        // Arrange
        RoutineRepository repo = new RoutineRepository(_factory);
        repo.Add(NewRoutine(40));
        Routine routine = repo.GetAll()[0];
        routine.Exercises = new List<Exercise>();
        Exercise e = new Exercise();
        e.Name = "Bench press";
        e.Sets = 4;
        e.Reps = 8;
        e.WeightKg = 60;
        routine.Exercises.Add(e);
        repo.Update(routine);

        // Act
        Routine after = repo.GetById(routine.Id);

        // Assert
        Assert.AreEqual(1, after.Exercises.Count);
        Assert.AreEqual("Bench press", after.Exercises[0].Name);
    }

    /// <summary>Deleting a routine also deletes its exercises.</summary>
    [TestMethod]
    public void Routine_Delete_RemovesExercises()
    {
        // Arrange
        RoutineRepository repo = new RoutineRepository(_factory);
        repo.Add(NewRoutine(40));
        int id = repo.GetAll()[0].Id;

        // Act
        repo.Delete(id);

        // Assert
        using (StrongHubContext context = _factory.CreateDbContext())
        {
            Assert.AreEqual(0, context.Exercises.Count());
        }
    }

    /// <summary>Makes a routine with one exercise.</summary>
    private static Routine NewRoutine(double weight)
    {
        Routine r = new Routine();
        r.UserId = 1;
        r.TrainerId = 1;
        r.Name = "Legs day";
        r.StartDate = DateTime.Today;
        r.EndDate = DateTime.Today.AddDays(7);
        Exercise e = new Exercise();
        e.Name = "Squat";
        e.Sets = 3;
        e.Reps = 10;
        e.WeightKg = weight;
        r.Exercises.Add(e);
        return r;
    }
}
