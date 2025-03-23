using FlightManagement.BL.Domain;
using Microsoft.AspNetCore.Identity;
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

    public Flight ReadFlightWithAirportsAndPilots(int flightId)
    {
        return _context.Flights
            .Include(f => f.Pilot)
            .Include(f => f.Maintainer)
            .Include(f => f.FlightAirports)
            .ThenInclude(fa => fa.Airport)
            .FirstOrDefault(f => f.FlightId == flightId);
    }

    public IEnumerable<Flight> ReadAllFlights()
    {
        return _context.Flights.ToList();
    }

    public IEnumerable<Flight> ReadFlightsByTypeAndOrDate(FlightType? flightType = null, DateTime? date = null)
    {
        var query = _context.Flights.AsQueryable();

        if (flightType.HasValue) query = query.Where(f => f.Type == flightType.Value);

        if (date.HasValue) query = query.Where(f => f.DepartureDateTime.Date == date.Value.Date);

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

    public IEnumerable<Airport> ReadAllAirportsWithFlights()
    {
        return _context.Airports.Include(a => a.FlightAirports)
            .ThenInclude(fa => fa.Flight)
            .ThenInclude(f => f.Pilot)
            .ToList();
    }


    public IEnumerable<Flight> ReadAllFlightsWithPilot()
    {
        return _context.Flights.Include(f => f.FlightAirports)
            .ThenInclude(fa => fa.Airport)
            .Include(p => p.Pilot)
            .ToList();
    }

    public IEnumerable<Airport> ReadAirportsByCountry(string country)
    {
        return _context.Airports
            .Where(a => a.Country == country)
            .ToList();
    }

    public IEnumerable<Flight> ReadFlightsOfAirport(int airportId)
    {
        return _context.FlightAirports
            .Where(fa => fa.Airport.AirportId == airportId)
            .Select(fa => fa.Flight)
            .ToList();
    }

    public IEnumerable<Flight> ReadAvailableFlights(int airportId)
    {
        return _context.Flights
            .Where(f => f.FlightAirports.All(fa => fa.Airport.AirportId != airportId))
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

    public Pilot ReadPilotById(int pilotId)
    {
        return _context.Pilots.Find(pilotId);
    }

    public Pilot CreatePilot(Pilot pilot)
    {
        _context.Pilots.Add(pilot);
        _context.SaveChanges();
        return pilot;
    }

    public void CreateFlightAirport(FlightAirport flightAirport)
    {
        _context.FlightAirports.Add(flightAirport);
        _context.SaveChanges();
    }

    public void DeleteFlightAirport(int flightId, int airportId)
    {
        var faToDelete = _context.FlightAirports.Find(flightId, airportId);
        _context.FlightAirports.Remove(faToDelete);
        _context.SaveChanges();
    }

    public IEnumerable<Airport> ReadAirportsOfFlight(int flightId)
    {
        return _context.Airports
            .Where(a => a.FlightAirports.Any(fa => fa.Flight.FlightId == flightId))
            .ToList();
    }

    public IdentityUser ReadMaintainer(string userName)
    {
        return _context.Users.FirstOrDefault(u => u.UserName == userName);
    }

    public void UpdateFlight(Flight flight)
    {
        _context.Flights.Update(flight);
        _context.SaveChanges();
    }
}