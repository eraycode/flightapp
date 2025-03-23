using System.ComponentModel.DataAnnotations;
using FlightManagement.BL.Domain;
using FlightManagement.DAL;
using Microsoft.AspNetCore.Identity;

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

    public Flight GetFlightWithAirports(int flightId)
    {
        return _repo.ReadFlightWithAirportsAndPilots(flightId);
    }

    public IEnumerable<Flight> GetAllFlightsWithPilot()
    {
        return _repo.ReadAllFlightsWithPilot();
    }

    public IEnumerable<Flight> GetAllFlights()
    {
        return _repo.ReadAllFlights();
    }

    public IEnumerable<Flight> GetFlightsByTypeAndOrDate(FlightType? flightType, DateTime? date)
    {
        return _repo.ReadFlightsByTypeAndOrDate(flightType, date);
    }

    public Flight AddFlight(Pilot pilot, FlightType flightType, DateTime departureDateTime, double duration)
    {
        var flight = new Flight
        {
            Pilot = pilot, DepartureDateTime = departureDateTime, Duration = duration, Type = flightType
        };
        _repo.CreateFlight(flight);
        Validate(flight);
        return flight;
    }

    public Airport GetAirport(int airportId)
    {
        return _repo.ReadAirport(airportId);
    }

    public IEnumerable<Flight> GetAvailableFlightsForAirport(int airportId)
    {
        return _repo.ReadAvailableFlights(airportId);
    }

    public IEnumerable<Flight> GetFlightsOfAirport(int airportId)
    {
        return _repo.ReadFlightsOfAirport(airportId);
    }

    public Pilot GetPilotById(int pilotId)
    {
        return _repo.ReadPilotById(pilotId);
    }

    public Pilot AddPilot(string name, int age, decimal? flightHours)
    {
        var pilot = new Pilot { Name = name, Age = age, FlightHours = flightHours, Flights = new List<Flight>() };
        Validate(pilot);
        _repo.CreatePilot(pilot);
        return pilot;
    }

    public IEnumerable<Airport> GetAllAirportsWithFlights()
    {
        return _repo.ReadAllAirportsWithFlights();
    }

    public IEnumerable<Airport> GetAirportsByCountry(string country)
    {
        return _repo.ReadAirportsByCountry(country);
    }

    public Airport AddAirport(string name, string country, string code)
    {
        var airport = new Airport
            { Name = name, AirportId = 0, Country = country, Code = code, FlightAirports = new List<FlightAirport>() };
        Validate(airport);
        _repo.CreateAirport(airport);
        return airport;
    }

    public IEnumerable<Pilot> GetAllPilots()
    {
        return _repo.ReadAllPilots();
    }

    public void AddFlightToAirport(int flightid, int airportId, int airportRole)
    {
        Console.WriteLine("Adding flight to airport");
        var flightAirport = new FlightAirport
        {
            Flight = GetFlight(flightid),
            Airport = GetAirport(airportId),
            Role = airportRole == 1 ? AirportRole.Departure : AirportRole.Arrival
        };
        _repo.CreateFlightAirport(flightAirport);
    }

    public void RemoveFlightAirport(int flightId, int airportId)
    {
        _repo.DeleteFlightAirport(flightId, airportId);
    }

    public IEnumerable<Airport> GetAirportsOfFlight(int flightId)
    {
        return _repo.ReadAirportsOfFlight(flightId);
    }

    public IdentityUser GetMaintainer(string maintainerName)
    {
        return _repo.ReadMaintainer(maintainerName);
    }

    public void UpdateFlight(Flight flight)
    {
        Validate(flight);
        _repo.UpdateFlight(flight);
    }

    public Flight AddFlight(Pilot pilot, DateTime departureDateTime, double duration, FlightType flightType,
        int airportOneId, int airportTwoId)
    {
        var flight = new Flight
        {
            Pilot = pilot, DepartureDateTime = departureDateTime, Duration = duration, Type = flightType,
            FlightAirports = new List<FlightAirport>()
        };
        flight.FlightAirports.Add(new FlightAirport
            { Flight = flight, Airport = GetAirport(airportOneId), Role = AirportRole.Departure });
        flight.FlightAirports.Add(new FlightAirport
            { Flight = flight, Airport = GetAirport(airportTwoId), Role = AirportRole.Arrival });
        Validate(flight);
        _repo.CreateFlight(flight);
        return flight;
    }

    private void Validate(object model)
    {
        ICollection<ValidationResult> errors = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(model, new ValidationContext(model), errors, true);

        if (!isValid)
        {
            var errorMessages = string.Join("|", errors.Select(e => e.ErrorMessage));
            throw new ValidationException(errorMessages);
        }
    }
}