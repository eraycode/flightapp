using FlightManagement.BL.Domain;

namespace FlightManagement.BL;

public interface IManager
{
    public Flight GetFlight(int flightId);
    public Flight GetFlightWithAirports(int flightId);
    public IEnumerable<Flight> GetAllFlightsWithPilot();
    public IEnumerable<Flight> GetAllFlights();
    public IEnumerable<Flight> GetFlightsByTypeAndOrDate(FlightType? flightType, DateTime? date);

    public Flight AddFlight(Pilot pilot, DateTime departureDateTime, double duration, FlightType flightType,
        int airportOneId, int airportTwoId);
    public Flight AddFlight(FlightType flightType, DateTime departureDateTime, double duration);

    public Airport GetAirport(int airportId);
    public IEnumerable<Airport> GetAllAirportsWithFlights();
    public IEnumerable<Airport> GetAirportsByCountry(string country);
    public Airport AddAirport(string name, string country, string code);
    public void AddFlightToAirport(int flightid, int airportId, int airportRole);
    public void RemoveFlightAirport(int flightId, int airportId);
    public IEnumerable<Airport> GetAirportsOfFlight(int flightId);
    public IEnumerable<Pilot> GetAllPilots();
}