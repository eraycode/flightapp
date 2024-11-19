namespace FlightManagement.BL.Domain;

public class Flight
{
    // relatie properties
    public int FlightId { get;  set; }
    public IList<Airport> Airports { get; set; } = new List<Airport>();
    public Pilot Pilot { get; set; }

    // class properties
    public DateTime DepartureDate { get; set; }
    public double Duration { get; set; }
    public FlightType Type { get; set; }

    public Flight(int flightId, Pilot pilot, DateTime departureDate, double duration, FlightType type)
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