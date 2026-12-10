using Microsoft.EntityFrameworkCore;
using StrongHub.Models;

namespace StrongHub.Data;

/// <summary>
/// Describes the SQLite database: one table per DbSet.
/// Entity Framework creates the tables from the model classes.
/// </summary>
public class StrongHubContext : DbContext
{
    /// <summary>Creates the context with the connection options (SQLite file).</summary>
    public StrongHubContext(DbContextOptions<StrongHubContext> options) : base(options)
    {
    }

    /// <summary>Table of members.</summary>
    public DbSet<BasicUser> Members { get; set; }
    /// <summary>Table of trainers.</summary>
    public DbSet<Trainer> Trainers { get; set; }
    /// <summary>Table of administrators.</summary>
    public DbSet<Admin> Admins { get; set; }
    /// <summary>Table of routines.</summary>
    public DbSet<Routine> Routines { get; set; }
    /// <summary>Table of exercises (many exercises belong to one routine).</summary>
    public DbSet<Exercise> Exercises { get; set; }
    /// <summary>Table of weight changes made to routines.</summary>
    public DbSet<RoutineChange> RoutineChanges { get; set; }
    /// <summary>Table of visits.</summary>
    public DbSet<Visit> Visits { get; set; }
    /// <summary>Table of body measurements.</summary>
    public DbSet<Measurement> Measurements { get; set; }
    /// <summary>Table of badges.</summary>
    public DbSet<Badge> Badges { get; set; }
    /// <summary>Table of notifications.</summary>
    public DbSet<Notification> Notifications { get; set; }
    /// <summary>Table of payments.</summary>
    public DbSet<Payment> Payments { get; set; }
    /// <summary>Table of invoices.</summary>
    public DbSet<Invoice> Invoices { get; set; }

    /// <summary>Extra rules of the model: the abstract User is not a table, and one routine has many exercises.</summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Ignore<User>();

        modelBuilder.Entity<Routine>()
            .HasMany(r => r.Exercises)
            .WithOne()
            .HasForeignKey(e => e.RoutineId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
