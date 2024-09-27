namespace CA;

public class Airport
{
    public string Name { get; private set; }
    public int AirportId { get; private set; }
    public string Location { get; private set; }
    public string Country { get; private set; }
    
    //relatie property
    // Zodat er per luchthaven kan worden opgezocht welke vluchten er zijn
    public List<Flight> Flights { get; private set; } = new List<Flight>();
    
    public Airport(string name, int airportId, string country, string location)
    {
        Name = name;
        AirportId = airportId;
        Country = country;
        Location = location;
    }
    
    public override string ToString()
    {
        return $"{Name} | ID: {AirportId} | {Location} | {Country} | Flights: {Flights.Count}";
    }
} 