using FlightManagement.BL.Domain;

namespace FlightManagement.BL;

public interface IManager
{
    public Flight GetFlight(int flightId);
    public IEnumerable<Flight> GetAllFlightsWithPilot();
    public IEnumerable<Flight> GetFlightsByTypeAndOrDate(FlightType? flightType, DateTime? date);

    public Flight AddFlight(Pilot pilot, DateTime departureDateTime, double duration, FlightType flightType,
        int airportOneId, int airportTwoId);

    public Airport GetAirport(int airportId);
    public IEnumerable<Airport> GetAllAirportsWithFlights();
    public IEnumerable<Airport> GetAirportsByCountry(string country);
    public Airport AddAirport(string name, string country, string code);
    public void AddFlightAirport(FlightAirport flightAirport);
    public void DeleteFlightAirport(int flightId, int airportId);
    public IEnumerable<Airport> GetAirportsOfFlight(int flightId);
    public IEnumerable<Pilot> GetAllPilots();
}