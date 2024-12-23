using FlightManagement.BL.Domain;

namespace FlightManagement.DAL;

public class InMemoryRepository : IRepository
{
    private static List<Airport> _airports = new List<Airport>();
    private static List<Flight> _flights = new List<Flight>();
    private static List<Pilot> _pilots = new List<Pilot>();

    public IEnumerable<Pilot> ReadAllPilots()
    {
        return _pilots;
    }

    public Flight ReadFlight(int flightId)
    {
        return _flights.SingleOrDefault(f => f.FlightId == flightId);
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

    public Airport ReadAirport(int airportId)
    {
        return _airports.SingleOrDefault(a => a.AirportId == airportId);
    }

    public IEnumerable<Airport> ReadAllAirports()
    {
        return _airports;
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

    public static void Seed()
    {
        // Test data + id's geinitialiseerd
        Pilot pilot1 = new Pilot { PilotId = 1, Name = "Eray Zati", Age = 19, FlightHours = 100 };
        Pilot pilot2 = new Pilot { PilotId = 2, Name = "Brad Pitt", Age = 28, FlightHours = 800 };
        Pilot pilot3 = new Pilot { PilotId = 3, Name = "Arda Güler", Age = 19, FlightHours = 400 };

        Airport bru = new Airport
        {
            Name = "Brussels Airport", AirportId = 1, Country = "Belgium", Code = "BRU",
            Flights = new List<FlightAirport>()
        };
        Airport iga = new Airport
        {
            Name = "Istanbul Airport", AirportId = 2, Country = "Turkey", Code = "IGA",
            Flights = new List<FlightAirport>()
        };
        Airport dxb = new Airport
        {
            Name = "Dubai Airport", AirportId = 3, Country = "United Arab Emirates", Code = "DXB",
            Flights = new List<FlightAirport>()
        };
        Airport anr = new Airport
        {
            Name = "Antwerpen Airport", AirportId = 4, Country = "Belgium", Code = "ANR",
            Flights = new List<FlightAirport>()
        };

        Flight flight1 = new Flight
        {
            FlightId = 1, Pilot = pilot3, DepartureDateTime = new DateTime(2024, 9, 26, 0, 0, 0), Duration = 1.5,
            Type = FlightType.Domestic, Airports = new List<FlightAirport>()
        };
        Flight flight2 = new Flight
        {
            FlightId = 2, Pilot = pilot2, DepartureDateTime = new DateTime(2024, 9, 27, 0, 0, 0), Duration = 2.5,
            Type = FlightType.International, Airports = new List<FlightAirport>()
        };
        Flight flight3 = new Flight
        {
            FlightId = 3, Pilot = pilot1, DepartureDateTime = new DateTime(2024, 9, 28, 00, 0, 0), Duration = 3.5,
            Type = FlightType.Private, Airports = new List<FlightAirport>()
        };
        Flight flight4 = new Flight
        {
            FlightId = 4, Pilot = pilot2, DepartureDateTime = new DateTime(2024, 9, 28, 0, 0, 0), Duration = 3.5,
            Type = FlightType.International, Airports = new List<FlightAirport>()
        };


        // Brussels -> Antwerp
        // 26/09/2024 08:00
        // 1.5 hours
        // Domestic
        flight1.Airports.Add(new FlightAirport { Flight = flight1, Airport = bru, Role = AirportRole.Departure });
        flight1.Airports.Add(new FlightAirport { Flight = flight1, Airport = bru, Role = AirportRole.Arrival });

        // Dubai -> Istanbul
        // 27/09/2024 09:00
        // 2.5 hours
        // International
        flight2.Airports.Add(new FlightAirport { Flight = flight2, Airport = dxb, Role = AirportRole.Departure });
        flight2.Airports.Add(new FlightAirport { Flight = flight2, Airport = iga, Role = AirportRole.Arrival });

        // Brussels -> Dubai
        // 28/09/2024 10:00
        // 3.5 hours
        // Private
        flight3.Airports.Add(new FlightAirport { Flight = flight2, Airport = bru, Role = AirportRole.Departure });
        flight3.Airports.Add(new FlightAirport { Flight = flight2, Airport = dxb, Role = AirportRole.Arrival });

        // Antwerp -> Istanbul
        // 28/09/2024 11:00
        // 3.5 hours
        // International
        flight4.Airports.Add(new FlightAirport { Flight = flight4, Airport = anr, Role = AirportRole.Departure });
        flight4.Airports.Add(new FlightAirport { Flight = flight4, Airport = iga, Role = AirportRole.Arrival });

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