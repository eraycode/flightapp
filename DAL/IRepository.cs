using FlightManagement.BL.Domain;

namespace FlightManagement.DAL;

public interface IRepository
{
    Flight ReadFlight(int flightID);

    // TODO eager loading
    IEnumerable<Airport> ReadAllAirportsWithFlights();

    // TODO eager loading
    IEnumerable<Flight> ReadAllFlightsWithPilot();
    IEnumerable<Flight> ReadFlightsByTypeAndOrDate(FlightType? flightType, DateTime? date);
    Flight CreateFlight(Flight flight);

    Airport ReadAirport(int airportID);
    IEnumerable<Airport> ReadAirportsByCountry(string country);
    Airport CreateAirport(Airport airport);

    IEnumerable<Pilot> ReadAllPilots(); // TODO
}