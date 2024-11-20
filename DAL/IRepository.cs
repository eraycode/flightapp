using FlightManagement.BL.Domain;

namespace FlightManagement.DAL;

public interface IRepository
{
    Flight ReadFlight(int flightID);
    IEnumerable<Flight> ReadAllFlights();
    IEnumerable<Flight> ReadFlightsByTypeAndOrDate(FlightType? flightType, DateTime? date);
    void CreateFlight(Flight flight);
    
    Airport ReadAirport(int airportID);
    IEnumerable<Airport> ReadAllAirports();
    IEnumerable<Airport> ReadAirportsByCountry(string country);
    void CreateAirport(Airport airport);
}