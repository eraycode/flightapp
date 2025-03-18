using FlightManagement.BL;
using FlightManagement.DAL;
using FlightManagement.DAL.EF;
using Microsoft.EntityFrameworkCore;

namespace FlightManagement.UI.CA;

public class Program
{
    public static void Main()
    {
        var flightDbContextOptionsBuilder =
            new DbContextOptionsBuilder<FlightDbContext>();
        flightDbContextOptionsBuilder.UseSqlite("Data Source=../../../../FlightManagementDb_EFCodeFirst.db");
        var context = new FlightDbContext(flightDbContextOptionsBuilder.Options);

        IRepository repo = new EFRepository(context);
        IManager manager = new Manager(repo);

        var ui = new ConsoleUi(manager);

        // parameter True word meegegeven om elke keer te beginnen met dezelfde dummy data.
        // U kunt dit weghalen voor de flights en airports die worden aangemaakt te behouden.
        var dataSeeder = new DataSeeder(context);
        if (context.CreateDatabase(true)) dataSeeder.Seed();

        ui.Run();
    }
}