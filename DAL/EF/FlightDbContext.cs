using System.Diagnostics;
using FlightManagement.BL.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FlightManagement.DAL.EF;

public class FlightDbContext : IdentityDbContext
{
    public DbSet<Flight> Flights { get; set; }
    public DbSet<Airport> Airports { get; set; }
    public DbSet<Pilot> Pilots { get; set; }
    public DbSet<FlightAirport> FlightAirports { get; set; }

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
        base.OnModelCreating(modelBuilder);

        // Pilot zijn FlighHours was een Text veld in de database, maar moet een REAL veld zijn.
        modelBuilder.Entity<Pilot>()
            .Property(p => p.FlightHours)
            .HasColumnType("REAL");

        // Flight *-op-* Airport (met tussen entiteit FlightAirport)
        modelBuilder.Entity<FlightAirport>()
            .Property<int>("fkFlightId");
        modelBuilder.Entity<FlightAirport>()
            .Property<int>("fkAirportId");

        // Flight heeft maximum 2 Airports
        modelBuilder.Entity<FlightAirport>()
            .HasOne(fa => fa.Flight)
            .WithMany(f => f.FlightAirports)
            .HasForeignKey("fkFlightId")
            .IsRequired(false);
        // Airport heeft meerdere Flights
        modelBuilder.Entity<FlightAirport>()
            .HasOne(fa => fa.Airport)
            .WithMany(a => a.FlightAirports)
            .HasForeignKey("fkAirportId")
            .IsRequired();

        modelBuilder.Entity<FlightAirport>()
            .HasKey("fkFlightId", "fkAirportId"); // Composite key

        //Flight heeft 1 Pilot,  die Pilot heeft meerdere Flights
        modelBuilder.Entity<Flight>()
            .HasOne(f => f.Pilot)
            .WithMany(p => p.Flights)
            .IsRequired();
    }
}