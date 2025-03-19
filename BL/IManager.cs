using FlightManagement.BL.Domain;
using Microsoft.AspNetCore.Identity;

namespace FlightManagement.BL;

public interface IManager
{
    public Flight GetFlight(int flightId);
    public Flight GetFlightWithAirports(int flightId);
    public IEnumerable<Flight> GetAllFlightsWithPilot();
    public IEnumerable<Flight> GetAllFlights();
    public IEnumerable<Flight> GetFlightsByTypeAndOrDate(FlightType? flightType, DateTime? date);

    public Flight AddFlight(Pilot pilot, FlightType flightType, DateTime departureDateTime, double duration);

    public Airport GetAirport(int airportId);
    public IEnumerable<Airport> GetAllAirportsWithFlights();
    public IEnumerable<Airport> GetAirportsByCountry(string country);
    public IEnumerable<Flight> GetFlightsOfAirport(int airportId);
    public Airport AddAirport(string name, string country, string code);
    public void AddFlightToAirport(int flightid, int airportId, int airportRole);
    public void RemoveFlightAirport(int flightId, int airportId);
    public IEnumerable<Airport> GetAirportsOfFlight(int flightId);
    public IEnumerable<Pilot> GetAllPilots();
    public Pilot GetPilotById(int pilotId);
    public Pilot AddPilot(string name, int age, decimal? flightHours);
    public IEnumerable<Flight> GetAvailableFlightsForAirport(int airportId);

    public IdentityUser GetMaintainer(string maintainerName);
    public void UpdateFlight(Flight flight);
}