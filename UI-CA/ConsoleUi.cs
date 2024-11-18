using FlightManagement.BL;
using FlightManagement.BL.Domain;
namespace FlightManagement.UI_CA;

public class ConsoleUi
{
    private readonly IManager _flightManager;

    public ConsoleUi(IManager flightManager)
    {
        _flightManager = flightManager;
    }
    
    public void Run()
    {
        DateTime dateTime = DateTime.Now;
        FlightType flightType = FlightType.Domestic;
        
        Flight newFlight = _flightManager.AddFlight(new Pilot(9, "Eray Zati", 19, 0), dateTime, 2.5, flightType);
        
        Console.WriteLine(newFlight);
    }
}