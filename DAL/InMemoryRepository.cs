using FlightManagement.BL.Domain;

namespace FlightManagement.DAL;

public class InMemoryRepository : IRepository
{
    private static List<Airport> _airports = new List<Airport>();
    private static List<Flight> _flights = new List<Flight>();
    public static List<Pilot> _pilots = new List<Pilot>();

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

    public void CreateFlight(Flight flight)
    {
        if (_flights.Count == 0 || _flights == null)
            flight.FlightId = 1;
        else
            flight.FlightId = _flights.Max(f => f.FlightId) + 1;
        _flights.Add(flight);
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

    public void CreateAirport(Airport airport)
    {
        if (_airports.Count == 0 || _airports == null)
            airport.AirportId = 1;
        else
            airport.AirportId = _airports.Max(a => a.AirportId) + 1;
        _airports.Add(airport);
    }

    public static void Seed()
    {
        // Test data + id's geinitialiseerd
        Pilot pilot1 = new Pilot(1, "Eray Zati", 19, 100);
        Pilot pilot2 = new Pilot(2, "Brad Pitt", 28, 800);
        Pilot pilot3 = new Pilot(3, "Arda Güler", 19, 400);

        Airport ap1 = new Airport("Brussels Airport", 1, "Belgium", "BRU");
        Airport ap2 = new Airport("Istanbul Airport", 2, "Turkey", "IGA");
        Airport ap3 = new Airport("Dubai Airport", 3, "United Arab Emirates", "DXB");
        Airport ap4 = new Airport("Antwerpen Airport", 4, "Belgium", "ANR");

        Flight flight1 = new Flight(1, pilot3, new DateTime(2024, 9, 26, 0, 0, 0), 1.5, FlightType.Domestic);
        Flight flight2 = new Flight(2, pilot2, new DateTime(2024, 9, 27, 0, 0, 0), 2.5, FlightType.International);
        Flight flight3 = new Flight(3, pilot1, new DateTime(2024, 9, 28, 00, 0, 0), 3.5, FlightType.Private);
        Flight flight4 = new Flight(4, pilot2, new DateTime(2024, 9, 28, 0, 0, 0), 3.5, FlightType.International);
        
        // Test validatie
        Flight flight5 = new Flight(5, pilot1, new DateTime(2023, 9, 29, 0, 0, 0), 0, FlightType.Domestic);
        
        // Brussels -> Antwerp
        // 26/09/2024 08:00
        // 1.5 hours
        // Domestic
        flight1.Airports.Add(ap1);
        flight1.Airports.Add(ap4);
        ap1.Flights.Add(flight1);
        ap4.Flights.Add(flight1);

        // Dubai -> Istanbul
        // 27/09/2024 09:00
        // 2.5 hours
        // International
        flight2.Airports.Add(ap3);
        flight2.Airports.Add(ap2);
        ap3.Flights.Add(flight1);
        ap2.Flights.Add(flight1);

        // Brussels -> Dubai
        // 28/09/2024 10:00
        // 3.5 hours
        // Private
        flight3.Airports.Add(ap1);
        flight3.Airports.Add(ap3);
        ap1.Flights.Add(flight1);
        ap3.Flights.Add(flight1);

        // Antwerp -> Istanbul
        // 28/09/2024 11:00
        // 3.5 hours
        // International
        flight4.Airports.Add(ap4);
        flight4.Airports.Add(ap2);
        ap4.Flights.Add(flight1);
        ap2.Flights.Add(flight1);


        // Lijst vullen
        _airports.Add(ap1);
        _airports.Add(ap2);
        _airports.Add(ap3);
        _airports.Add(ap4);
            
        
        _flights.Add(flight1);
        _flights.Add(flight2);
        _flights.Add(flight3);
        _flights.Add(flight4);
        
        _pilots.Add(pilot1);
        _pilots.Add(pilot2);
        _pilots.Add(pilot3);
        
    }
}