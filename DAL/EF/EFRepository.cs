using FlightManagement.BL.Domain;
using Microsoft.EntityFrameworkCore;

namespace FlightManagement.DAL.EF;

public class EFRepository : IRepository
{
    private readonly FlightDbContext _context;

    public EFRepository(FlightDbContext context)
    {
        _context = context;
    }

    public Flight ReadFlight(int flightId)
    {
        return _context.Flights.Find(flightId);
    }

    public IEnumerable<Flight> ReadAllFlights()
    {
        return _context.Flights.ToList();
    }

    public IEnumerable<Flight> ReadFlightsByTypeAndOrDate(FlightType? flightType = null, DateTime? date = null)
    {
        IQueryable<Flight> query = _context.Flights.AsQueryable();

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

    public IEnumerable<Airport> ReadAllAirportsWithFlights()
    {
        return _context.Airports.Include(a => a.FlightAirports)
            .ThenInclude(fa => fa.Flight)
            .ThenInclude(f => f.Pilot)
            .ToList();
    }

    public IEnumerable<Flight> ReadAllFlightsWithPilot()
    {
        return _context.Flights.Include(f => f.Pilot)
            .ToList();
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

    public IEnumerable<Pilot> ReadAllPilots()
    {
        return _context.Pilots.ToList();
    }
}