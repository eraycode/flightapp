using FlightManagement.DAL;
using FlightManagement.BL;

namespace FlightManagement.UI.CA;

public class Program
{
    public static void Main()
    {
        IRepository repo = new InMemoryRepository();
        IManager manager = new Manager(repo);
        
        ConsoleUi ui = new ConsoleUi(manager);
        
        InMemoryRepository.Seed();
        ui.Run();
    }
}
