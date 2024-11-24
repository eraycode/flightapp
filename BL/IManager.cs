using FlightManagement.BL.Domain;

namespace FlightManagement.BL;

public interface IManager
{
    Flight GetFlight(int flightId);
    IEnumerable<Flight> GetAllFlights();
    IEnumerable<Flight> GetFlightsByTypeAndOrDate(FlightType? flightType, DateTime? date);
    Flight AddFlight(Pilot pilot, DateTime departureDateTime, double duration, FlightType flightType,  int airportOneId, int airportTwoId);

    Airport GetAirport(int airportId);
    IEnumerable<Airport> GetAllAirports();
    IEnumerable<Airport> GetAirportsByCountry(string country);
    Airport AddAirport(string name, string country, string code);
}