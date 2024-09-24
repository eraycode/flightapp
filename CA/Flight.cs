namespace CA;

public class Flight
{
    // relational properties
    public int FlightId { get; set; }
    public int DestinationAirportId { get; set; }
    public int DepartureAirportId { get; set; }
    public int PilotId { get; set; }
    
    // class properties
    public DateTime DepartureDate { get; set; }
    public decimal Duration { get; set; }
    public FlightType Type { get; set; }
    
    public Flight() {}

    public Flight(int flightId, int destinationAirportId, int departureAirportId, int pilotId, DateTime departureDate, decimal duration, FlightType type)
    {
        FlightId = flightId;
        DestinationAirportId = destinationAirportId;
        DepartureAirportId = departureAirportId;
        PilotId = pilotId;
        DepartureDate = departureDate;
        Duration = duration;
        Type = type;
    }

    public override string ToString()
    {
        return $"FlightId: {FlightId}\nDestinationAirportId: {DestinationAirportId}\nDepartureAirportId: {DepartureAirportId}\nPilotId: {PilotId}\nDepartureDate: {DepartureDate}\nDuration: {Duration}\nType: {Type}";
    }
}