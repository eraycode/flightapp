using FlightManagement.BL.Domain;

namespace FlightManagement.DAL;

public interface IRepository
{
    Flight ReadFlight(int flightID);
    IEnumerable<Airport> ReadAllAirportsWithFlights();

    IEnumerable<Flight> ReadAllFlightsWithPilot();
    IEnumerable<Flight> ReadFlightsByTypeAndOrDate(FlightType? flightType, DateTime? date);
    Flight CreateFlight(Flight flight);

    Airport ReadAirport(int airportID);
    IEnumerable<Airport> ReadAirportsByCountry(string country);
    Airport CreateAirport(Airport airport);

    IEnumerable<Pilot> ReadAllPilots();
    void CreateFlightAirport(FlightAirport flightAirport);
    void DeleteFlightAirport(int flightId, int airportId);
    IEnumerable<Airport> ReadAirportsOfFlight(int flightId);
}