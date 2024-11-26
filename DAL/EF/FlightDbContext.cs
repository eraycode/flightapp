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
    
    public bool CreateDatabase(bool deleteIfExists = false)
    {
        if (deleteIfExists)
        {
            Database.EnsureDeleted();
        }
        return Database.EnsureCreated();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // activeer het gebruik van SQLite
            optionsBuilder.UseSqlite("Data Source=FlightManagementDb_EFCodeFirst.db");
        }
        optionsBuilder.LogTo(message => Debug.WriteLine(message), LogLevel.Information);
    }
    
}