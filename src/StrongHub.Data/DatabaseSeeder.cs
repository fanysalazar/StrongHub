using Microsoft.EntityFrameworkCore;
using StrongHub.Models;

namespace StrongHub.Data;

/// <summary>
/// Creates the database the first time the program runs and loads the test data
/// (50 members, 45 trainers, routines, visits and measurements) from the JSON files
/// of the first iteration. After this import the program only uses the database.
/// </summary>
public static class DatabaseSeeder
{
    // S2068: these are the documented demo passwords of the test data (see README).
    // They are stored hashed in the database and the administrator can reset them.
#pragma warning disable S2068
    /// <summary>Password given to every imported user. The administrator can reset it.</summary>
    public const string DefaultPassword = "Gym2026";

    /// <summary>Password of the administrator created by the system.</summary>
    public const string AdminPassword = "Admin2026";
#pragma warning restore S2068

    /// <summary>
    /// Creates the tables if they do not exist and, if the database is empty,
    /// imports the JSON files from the given folder.
    /// </summary>
    public static void Seed(IDbContextFactory<StrongHubContext> factory, string dataFolder)
    {
        using (StrongHubContext context = factory.CreateDbContext())
        {
            context.Database.EnsureCreated();
            if (context.Trainers.Any())
            {
                return; // the data was already imported
            }

            string hash = PasswordHasher.Hash(DefaultPassword);

            List<Trainer> trainers = new JsonRepository<Trainer>(Path.Combine(dataFolder, "trainers.json")).GetAll();
            foreach (Trainer t in trainers)
            {
                t.Password = hash;
            }
            context.Trainers.AddRange(trainers);

            List<BasicUser> members = new JsonRepository<BasicUser>(Path.Combine(dataFolder, "users.json")).GetAll();
            foreach (BasicUser m in members)
            {
                m.Password = hash;
            }
            context.Members.AddRange(members);

            context.Routines.AddRange(new JsonRepository<Routine>(Path.Combine(dataFolder, "routines.json")).GetAll());
            context.Visits.AddRange(new JsonRepository<Visit>(Path.Combine(dataFolder, "visits.json")).GetAll());
            context.Measurements.AddRange(new JsonRepository<Measurement>(Path.Combine(dataFolder, "measurements.json")).GetAll());

            Admin admin = new Admin();
            admin.Name = "Administrator";
            admin.Username = "admin";
            admin.Password = PasswordHasher.Hash(AdminPassword);
            context.Admins.Add(admin);

            context.SaveChanges();
        }
    }
}
