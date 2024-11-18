using FlightManagement.BL.Domain;

namespace DAL;

public interface IRepository
{
    Flight ReadFlight(int flightID);
    IEnumerable<Flight> ReadAllFlights();
    IEnumerable<Flight> ReadFlightsByType(FlightType flightType);
    void CreateFlight(Flight flight);
    
    Airport ReadAirport(int airportID);
    IEnumerable<Airport> ReadAllAirports();
    IEnumerable<Airport> ReadAirportsByCountry(string country);
    void CreateAirport(Airport airport);
}