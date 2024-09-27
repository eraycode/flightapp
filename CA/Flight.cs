namespace CA;

public class Flight
{
    // relatie properties
    public string FlightId { get; private set; }
    public List<Airport> Airports { get; private set; } = new List<Airport>();
    public Pilot Pilot { get; private set; }

    // class properties
    public DateTime DepartureDate { get; private set; }
    public double Duration { get; private set; }
    public FlightType Type { get; private set; }

    public Flight(string flightId, Pilot pilot, DateTime departureDate, double duration, FlightType type)
    {
        FlightId = flightId;
        Pilot = pilot;
        DepartureDate = departureDate;
        Duration = duration;
        Type = type;
    }

   public override string ToString()
{
    string stopsAt = Airports.Count > 2 ? $" {Airports[1].Name} => " : string.Empty;
    int lastIndex = Airports.Count - 1;
    return $"Flight {FlightId}\n{Airports[0].Name} => {stopsAt} {Airports[lastIndex].Name}\nDeparts at {DepartureDate}\nDuration: {Duration} hours\nType: {Type}";
}
}