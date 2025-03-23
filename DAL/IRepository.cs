using FlightManagement.BL.Domain;
using Microsoft.AspNetCore.Identity;

namespace FlightManagement.DAL;

public interface IRepository
{
    Flight ReadFlight(int flightId);
    Flight ReadFlightWithAirportsAndPilots(int flightId);
    IEnumerable<Airport> ReadAllAirportsWithFlights();

    IEnumerable<Flight> ReadAllFlightsWithPilot();
    IEnumerable<Flight> ReadAllFlights();
    IEnumerable<Flight> ReadFlightsByTypeAndOrDate(FlightType? flightType, DateTime? date);
    Flight CreateFlight(Flight flight);

    Airport ReadAirport(int airportId);
    public IEnumerable<Flight> ReadFlightsOfAirport(int airportId);
    public IEnumerable<Flight> ReadAvailableFlights(int airportId);
    IEnumerable<Airport> ReadAirportsByCountry(string country);
    Airport CreateAirport(Airport airport);

    IEnumerable<Pilot> ReadAllPilots();
    void CreateFlightAirport(FlightAirport flightAirport);
    void DeleteFlightAirport(int flightId, int airportId);
    IEnumerable<Airport> ReadAirportsOfFlight(int flightId);
    Pilot ReadPilotById(int pilotId);
    Pilot CreatePilot(Pilot pilot);
    public IdentityUser ReadMaintainer(string userName);
    public void UpdateFlight(Flight flight);
}