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
        Flight flight = new Flight { FlightId = 0, Pilot = pilot, DepartureDateTime = departureDateTime, Duration = duration, Type = flightType, Airports = new List<FlightAirport>() };
        flight.Airports.Add(new FlightAirport { Flight = flight, Airport = this.GetAirport(airportOneId), Role = AirportRole.Departure });
        flight.Airports.Add(new FlightAirport { Flight = flight, Airport = this.GetAirport(airportTwoId), Role = AirportRole.Arrival });
        Validate(flight);
        Console.WriteLine("adding flight");
        _repo.CreateFlight(flight);
        return flight;
    }
    
    public Airport GetAirport(int airportId)
    {
        return _repo.ReadAirport(airportId);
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
        Airport airport = new Airport { Name = name, AirportId = 0, Country = country, Code = code, Flights = new List<FlightAirport>()};
        Validate(airport);
        _repo.CreateAirport(airport);
        return airport;
    }
    
    // TODO
    public IEnumerable<Pilot> GetAllPilots()
    {
        return _repo.ReadAllPilots();
    }
    
    private void Validate(object model)
    {
        ICollection<ValidationResult> errors = new List<ValidationResult>();
        bool isValid = Validator.TryValidateObject(model, new ValidationContext(model), errors, true);
        
        if (!isValid)
        {
            string errorMessages = string.Join("|", errors.Select(e => e.ErrorMessage));
            throw new ValidationException(errorMessages);
        }
    }
}