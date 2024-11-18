using FlightManagement.BL.Domain;

namespace FlightManagement.BL;

public interface IManager
{
    Flight GetFlight(int flightId);
    IEnumerable<Flight> GetAllFlights();
    IEnumerable<Flight> GetFlightsByType(FlightType flightType);
    Flight AddFlight(Pilot pilot, DateTime departureDate, double duration, FlightType flightType);

    Airport GetAirport(int airportID);
    IEnumerable<Airport> GetAllAirports();
    IEnumerable<Airport> GetAirportsByCountry(string country);
    Airport AddAirport(string name, string country, string location);
}