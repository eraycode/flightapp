using FlightManagement.DAL;
using FlightManagement.BL;
using FlightManagement.DAL.EF;
using Microsoft.EntityFrameworkCore;

namespace FlightManagement.UI.CA;

public class Program
{
    public static void Main()
    {
        var dbOptionsBuilder = new DbContextOptionsBuilder<FlightDbContext>();
        dbOptionsBuilder.UseSqlite("Data Source=../../../../FlightManagementDb_EFCodeFirst.db");
        FlightDbContext context = new FlightDbContext(dbOptionsBuilder.Options);
        
        IRepository repo = new Repository(context);
        IManager manager = new Manager(repo);
        
        ConsoleUi ui = new ConsoleUi(manager);

        if(context.CreateDatabase()) DataSeeder.Seed(context);
        
        ui.Run();
    }
}
