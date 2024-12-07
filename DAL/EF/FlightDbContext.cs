using System.Diagnostics;
using FlightManagement.BL.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FlightManagement.DAL.EF;

public class FlightDbContext : DbContext
{
    public DbSet<Flight> Flights { get; set; }
    public DbSet<Airport> Airports { get; set; }
    public DbSet<Pilot> Pilots { get; set; }
    
    public FlightDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        
        if (!optionsBuilder.IsConfigured)
        {
            // activeer het gebruik van SQLite voor fall back
            optionsBuilder.UseSqlite("Data Source=FlightManagementDb_EFCodeFirst.db");
        }
        optionsBuilder.LogTo(message => Debug.WriteLine(message), LogLevel.Information);
    }
    
    public bool CreateDatabase(bool deleteIfExists = false)
    {
        if (deleteIfExists)
        {
            Database.EnsureDeleted();
        }
        return Database.EnsureCreated();
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Pilot zijn FlighHours was een Text veld in de database, maar moet een REAL veld zijn.
        modelBuilder.Entity<Pilot>()
            .Property(p => p.FlightHours)
            .HasColumnType("REAL");

        base.OnModelCreating(modelBuilder);
    }
}