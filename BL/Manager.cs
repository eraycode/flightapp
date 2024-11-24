using System.ComponentModel.DataAnnotations;
using FlightManagement.DAL;
using FlightManagement.BL.Domain;

namespace FlightManagement.BL;

public class Manager : IManager
{
    private readonly IRepository _repo;

    public Manager(IRepository repo)
    {
        _repo = repo;
    }
    
    public Flight GetFlight(int flightId)
    {
        return _repo.ReadFlight(flightId);
    }
    
    public IEnumerable<Flight> GetAllFlights()
    {
        return _repo.ReadAllFlights();
    }
    
    public IEnumerable<Flight> GetFlightsByTypeAndOrDate(FlightType? flightType, DateTime? date)
    {
        return _repo.ReadFlightsByTypeAndOrDate(flightType, date);
    }
    
    public Flight AddFlight(Pilot pilot, DateTime departureDateTime, double duration, FlightType flightType, int airportOneId, int airportTwoId)
    {
        Flight flight = new Flight(0, pilot, departureDateTime, duration, flightType);
        flight.Airports.Add(this.GetAirport(airportOneId));
        flight.Airports.Add(this.GetAirport(airportTwoId));
        this.Validate(flight);
        Console.WriteLine("adding flight");
        _repo.CreateFlight(flight);
        return flight;
    }
    
    public Airport GetAirport(int airportID)
    {
        return _repo.ReadAirport(airportID);
    }
    
    public IEnumerable<Airport> GetAllAirports()
    {
        return _repo.ReadAllAirports();
    }
    
    public IEnumerable<Airport> GetAirportsByCountry(string country)
    {
        return _repo.ReadAirportsByCountry(country);
    }
    
    public Airport AddAirport(string name, string country, string code)
    {
        Airport airport = new Airport(name, 0, country, code);
        this.Validate(airport);
        _repo.CreateAirport(airport);
        return airport;
    }
    
    private void Validate(Flight flight)
    {
      Validator.ValidateObject(flight, new ValidationContext(flight), true);
    }
    
    private void Validate(Airport airport)
    {
        Console.WriteLine("Validating airport");
        Validator.ValidateObject(airport, new ValidationContext(airport), true);
    }
}