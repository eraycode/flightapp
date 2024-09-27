namespace CA;

public class Program
{
    public static List<Pilot> Pilots { get; private set; }
    public static List<Flight> Flights { get; private set; }
    public static List<Airport> Airports { get; private set; }

    public static void Main(string[] args)
    {
        Seed();
        ConsoleUi consoleUi = new ConsoleUi();
        consoleUi.Run();
    }

    private static void Seed()
    {
        Pilots = new List<Pilot>();
        Flights = new List<Flight>();
        Airports = new List<Airport>();
        
        // Test data
        Pilot pilot1 = new Pilot(1, "Eray Zati", 19, 100);
        Pilot pilot2 = new Pilot(2, "Brad Pitt", 28, 800);
        Pilot pilot3 = new Pilot(2, "Arda Güler", 19, 400);
        
        Airport ap1 = new Airport("Brussels Airport", 1, "Belgium","BRU");
        Airport ap2 = new Airport("Istanbul Airport", 2, "Turkey","IGA");
        Airport ap3 = new Airport("Dubai Airport", 3, "United Arab Emirates","DXB");
        Airport ap4 = new Airport("Antwerpen Airport", 1, "Belgium","ANR");

        Flight flight1 = new Flight("0001", pilot3, new DateTime(2024, 9, 26, 8, 0, 0), 1.5, FlightType.Domestic);
        Flight flight2 = new Flight("0002", pilot2, new DateTime(2024, 9, 27, 9, 0, 0), 2.5, FlightType.International);
        Flight flight3 = new Flight("0003", pilot1, new DateTime(2024, 9, 28, 10, 0, 0), 3.5, FlightType.Private);
        Flight flight4 = new Flight("0004", pilot2, new DateTime(2024, 9, 28, 11, 0, 0), 3.5, FlightType.International);
        
        
        // Objectrelaties
        flight1.Airports.Add(ap1);
        flight1.Airports.Add(ap4);
        ap1.Flights.Add(flight1);
        ap4.Flights.Add(flight1);
        
        flight2.Airports.Add(ap3);
        flight2.Airports.Add(ap2);
        ap3.Flights.Add(flight1);
        ap2.Flights.Add(flight1);
        
        flight3.Airports.Add(ap1);
        flight3.Airports.Add(ap3);
        ap1.Flights.Add(flight1);
        ap3.Flights.Add(flight1);
        
        flight4.Airports.Add(ap4);
        flight4.Airports.Add(ap2);
        ap4.Flights.Add(flight1);
        ap2.Flights.Add(flight1);
        
        
        // Lijst vullen
        Airports.Add(ap1);
        Airports.Add(ap2);
        Airports.Add(ap3);
        Airports.Add(ap4);
        
        Flights.Add(flight1);
        Flights.Add(flight2);
        Flights.Add(flight3);
        Flights.Add(flight4);
        
    }
}