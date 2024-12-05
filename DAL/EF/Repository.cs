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
        var flights  = _context.Flights;
        return flights.ToList();
    }

    public IEnumerable<Flight> ReadFlightsByTypeAndOrDate(FlightType? flightType, DateTime? date)
    {
        IQueryable<Flight> query = _context.Flights.AsQueryable();

        /*if (flightType.HasValue && date.HasValue)
        {
            query = query.Where(f => f.Type == flightType.Value && f.DepartureDateTime.Date == date.Value.Date);
        }
        else*/
        
            if (flightType.HasValue)
            {
                query = query.Where(f => f.Type == flightType.Value);
            }

            if (date.HasValue)
            {
                query = query.Where(f => f.DepartureDateTime.Date == date.Value.Date);
            }
        
        return query.ToList();
    }

    public Flight CreateFlight(Flight flight)
    {
        _context.Flights.Add(flight);
        _context.SaveChanges();
        
        return flight;
    }

    public Airport ReadAirport(int airportId)
    {
        return _context.Airports.Find(airportId);
    }

    public IEnumerable<Airport> ReadAllAirports()
    {
        var airport = _context.Airports;
        return airport.ToList();
    }

    public IEnumerable<Airport> ReadAirportsByCountry(string country)
    {
        return _context.Airports
            .Where(a => a.Country == country)
            .ToList();
    }

    public Airport CreateAirport(Airport airport)
    {
        _context.Airports.Add(airport);
        _context.SaveChanges();
        
        return airport;
    }
    
    //TODO
    public IEnumerable<Pilot> ReadAllPilots()
    {
        return _context.Pilots.ToList();
    }
}