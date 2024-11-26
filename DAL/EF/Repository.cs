using FlightManagement.BL.Domain;

namespace FlightManagement.DAL.EF;

public class Repository : IRepository
{
    private readonly FlightDbContext _context;
    
    public Repository(FlightDbContext context)
    {
        _context = context;
    }
    
    public Flight ReadFlight(int flightId)
    {
        return _context.Flights.Find(flightId);
    }

    public IEnumerable<Flight> ReadAllFlights()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Flight> ReadFlightsByTypeAndOrDate(FlightType? flightType, DateTime? date)
    {
        throw new NotImplementedException();
    }

    public void CreateFlight(Flight flight)
    {
        throw new NotImplementedException();
    }

    public Airport ReadAirport(int airportId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Airport> ReadAllAirports()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Airport> ReadAirportsByCountry(string country)
    {
        throw new NotImplementedException();
    }

    public void CreateAirport(Airport airport)
    {
        throw new NotImplementedException();
    }
}