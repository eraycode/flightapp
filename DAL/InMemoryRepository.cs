using FlightManagement.BL.Domain;
using Microsoft.AspNetCore.Identity;

namespace FlightManagement.DAL;

public class InMemoryRepository : IRepository
{
    private static readonly List<Airport> _airports = new();
    private static readonly List<Flight> _flights = new();
    private static readonly List<Pilot> _pilots = new();

    public IEnumerable<Pilot> ReadAllPilots()
    {
        return _pilots;
    }

    public Flight ReadFlight(int flightId)
    {
        return _flights.SingleOrDefault(f => f.FlightId == flightId);
    }

    public Flight ReadFlightWithAirportsAndPilots(int flightId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Flight> ReadAllFlightsWithPilot()
    {
        throw new NotImplementedException();
    }

    public Pilot ReadPilotById(int pilotId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Flight> ReadAvailableFlights(int airportId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Flight> ReadFlightsOfAirport(int airportId)
    {
        throw new NotImplementedException();
    }

    public Pilot CreatePilot(Pilot pilot)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Flight> ReadAllFlights()
    {
        return _flights;
    }

    public IEnumerable<Flight> ReadFlightsByTypeAndOrDate(FlightType? flightType, DateTime? dateTime)
    {
        if (flightType == null && dateTime == null)
            return null;
        if (flightType != null && dateTime == null)
            return _flights.Where(f => f.Type == flightType);
        if (flightType == null)
            return _flights.Where(f => f.DepartureDateTime.Date == dateTime.Value.Date);

        return _flights.Where(f => f.Type == flightType && f.DepartureDateTime == dateTime);
    }

    public Flight CreateFlight(Flight flight)
    {
        if (_flights.Count == 0 || _flights == null)
            flight.FlightId = 1;
        else
            flight.FlightId = _flights.Max(f => f.FlightId) + 1;
        _flights.Add(flight);
        return flight;
    }

    public void UpdateFlight(Flight flight)
    {
        throw new NotImplementedException();
    }

    public Airport ReadAirport(int airportId)
    {
        return _airports.SingleOrDefault(a => a.AirportId == airportId);
    }

    public IEnumerable<Airport> ReadAllAirportsWithFlights()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Airport> ReadAirportsByCountry(string country)
    {
        return _airports.Where(a => a.Country == country);
    }

    public Airport CreateAirport(Airport airport)
    {
        if (_airports.Count == 0 || _airports == null)
            airport.AirportId = 1;
        else
            airport.AirportId = _airports.Max(a => a.AirportId) + 1;
        _airports.Add(airport);
        return airport;
    }

    public void CreateFlightAirport(FlightAirport flightAirport)
    {
        throw new NotImplementedException();
    }

    public void DeleteFlightAirport(int flightId, int airportId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Airport> ReadAirportsOfFlight(int flightId)
    {
        throw new NotImplementedException();
    }

    public IdentityUser ReadMaintainer(string userName)
    {
        throw new NotImplementedException();
    }

    public static void Seed()
    {
        // Test data + id's geinitialiseerd
        var pilot1 = new Pilot { PilotId = 1, Name = "Eray Zati", Age = 19, FlightHours = 100 };
        var pilot2 = new Pilot { PilotId = 2, Name = "Brad Pitt", Age = 28, FlightHours = 800 };
        var pilot3 = new Pilot { PilotId = 3, Name = "Arda Güler", Age = 19, FlightHours = 400 };

        var bru = new Airport
        {
            Name = "Brussels Airport", AirportId = 1, Country = "Belgium", Code = "BRU",
            FlightAirports = new List<FlightAirport>()
        };
        var iga = new Airport
        {
            Name = "Istanbul Airport", AirportId = 2, Country = "Turkey", Code = "IGA",
            FlightAirports = new List<FlightAirport>()
        };
        var dxb = new Airport
        {
            Name = "Dubai Airport", AirportId = 3, Country = "United Arab Emirates", Code = "DXB",
            FlightAirports = new List<FlightAirport>()
        };
        var anr = new Airport
        {
            Name = "Antwerpen Airport", AirportId = 4, Country = "Belgium", Code = "ANR",
            FlightAirports = new List<FlightAirport>()
        };

        var flight1 = new Flight
        {
            FlightId = 1, Pilot = pilot3, DepartureDateTime = new DateTime(2024, 9, 26, 0, 0, 0), Duration = 1.5,
            Type = FlightType.Domestic, FlightAirports = new List<FlightAirport>()
        };
        var flight2 = new Flight
        {
            FlightId = 2, Pilot = pilot2, DepartureDateTime = new DateTime(2024, 9, 27, 0, 0, 0), Duration = 2.5,
            Type = FlightType.International, FlightAirports = new List<FlightAirport>()
        };
        var flight3 = new Flight
        {
            FlightId = 3, Pilot = pilot1, DepartureDateTime = new DateTime(2024, 9, 28, 00, 0, 0), Duration = 3.5,
            Type = FlightType.Private, FlightAirports = new List<FlightAirport>()
        };
        var flight4 = new Flight
        {
            FlightId = 4, Pilot = pilot2, DepartureDateTime = new DateTime(2024, 9, 28, 0, 0, 0), Duration = 3.5,
            Type = FlightType.International, FlightAirports = new List<FlightAirport>()
        };


        // Brussels -> Antwerp
        // 26/09/2024 08:00
        // 1.5 hours
        // Domestic
        flight1.FlightAirports.Add(new FlightAirport { Flight = flight1, Airport = bru, Role = AirportRole.Departure });
        flight1.FlightAirports.Add(new FlightAirport { Flight = flight1, Airport = anr, Role = AirportRole.Arrival });
        bru.FlightAirports.Add(new FlightAirport { Flight = flight1, Airport = bru, Role = AirportRole.Departure });
        anr.FlightAirports.Add(new FlightAirport { Flight = flight1, Airport = anr, Role = AirportRole.Arrival });

        // Dubai -> Istanbul
        // 27/09/2024 09:00
        // 2.5 hours
        // International
        flight2.FlightAirports.Add(new FlightAirport { Flight = flight2, Airport = dxb, Role = AirportRole.Departure });
        flight2.FlightAirports.Add(new FlightAirport { Flight = flight2, Airport = iga, Role = AirportRole.Arrival });
        dxb.FlightAirports.Add(new FlightAirport { Flight = flight2, Airport = dxb, Role = AirportRole.Departure });
        iga.FlightAirports.Add(new FlightAirport { Flight = flight2, Airport = iga, Role = AirportRole.Arrival });

        // Brussels -> Dubai
        // 28/09/2024 10:00
        // 3.5 hours
        // Private
        flight3.FlightAirports.Add(new FlightAirport { Flight = flight2, Airport = bru, Role = AirportRole.Departure });
        flight3.FlightAirports.Add(new FlightAirport { Flight = flight2, Airport = dxb, Role = AirportRole.Arrival });
        bru.FlightAirports.Add(new FlightAirport { Flight = flight3, Airport = bru, Role = AirportRole.Departure });
        dxb.FlightAirports.Add(new FlightAirport { Flight = flight3, Airport = dxb, Role = AirportRole.Arrival });


        // Antwerp -> Istanbul
        // 28/09/2024 11:00
        // 3.5 hours
        // International
        flight4.FlightAirports.Add(new FlightAirport { Flight = flight4, Airport = anr, Role = AirportRole.Departure });
        flight4.FlightAirports.Add(new FlightAirport { Flight = flight4, Airport = iga, Role = AirportRole.Arrival });
        anr.FlightAirports.Add(new FlightAirport { Flight = flight4, Airport = anr, Role = AirportRole.Departure });
        iga.FlightAirports.Add(new FlightAirport { Flight = flight4, Airport = iga, Role = AirportRole.Arrival });

        _airports.Add(bru);
        _airports.Add(iga);
        _airports.Add(dxb);
        _airports.Add(anr);

        _flights.Add(flight1);
        _flights.Add(flight2);
        _flights.Add(flight3);
        _flights.Add(flight4);

        _pilots.Add(pilot1);
        _pilots.Add(pilot2);
        _pilots.Add(pilot3);
    }
}