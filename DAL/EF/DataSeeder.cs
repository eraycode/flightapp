using FlightManagement.BL.Domain;

namespace FlightManagement.DAL.EF;

public class DataSeeder
{
    private readonly FlightDbContext _context;

    public DataSeeder(FlightDbContext context)
    {
        _context = context;
    }

    public void Seed()
    {
        var eray = new Pilot
            { Name = "Eray Zati", Age = 19, FlightHours = 100, Flights = new List<Flight>() };
        var bradpitt = new Pilot
            { Name = "Brad Pitt", Age = 28, FlightHours = 800, Flights = new List<Flight>() };
        var arda = new Pilot
            { Name = "Arda Güler", Age = 19, FlightHours = 400, Flights = new List<Flight>() };
        var walid = new Pilot
            { Name = "Walid ElYahyaoui", Age = 20, FlightHours = 200, Flights = new List<Flight>() };
        var john = new Pilot
            { Name = "John Cena", Age = 21, FlightHours = 300, Flights = new List<Flight>() };

        var bru = new Airport
        {
            Name = "Brussels Airport", Country = "Belgium", Code = "BRU",
            FlightAirports = new List<FlightAirport>()
        };
        var iga = new Airport
        {
            Name = "Istanbul Airport", Country = "Turkey", Code = "IGA",
            FlightAirports = new List<FlightAirport>()
        };
        var dxb = new Airport
        {
            Name = "Dubai Airport", Country = "United Arab Emirates", Code = "DXB",
            FlightAirports = new List<FlightAirport>()
        };
        var anr = new Airport
        {
            Name = "Antwerpen Airport", Country = "Belgium", Code = "ANR",
            FlightAirports = new List<FlightAirport>()
        };

        var flight1 = new Flight
        {
            Pilot = arda, DepartureDateTime = new DateTime(2025, 9, 26, 8, 0, 0), Duration = 1.5,
            Type = FlightType.Domestic, FlightAirports = new List<FlightAirport>()
        };
        var flight2 = new Flight
        {
            Pilot = bradpitt, DepartureDateTime = new DateTime(2025, 9, 27, 9, 0, 0), Duration = 2.5,
            Type = FlightType.International, FlightAirports = new List<FlightAirport>()
        };
        var flight3 = new Flight
        {
            Pilot = eray, DepartureDateTime = new DateTime(2025, 9, 28, 10, 0, 0), Duration = 3.5,
            Type = FlightType.Private, FlightAirports = new List<FlightAirport>()
        };
        var flight4 = new Flight
        {
            Pilot = walid, DepartureDateTime = new DateTime(2025, 9, 28, 11, 0, 0), Duration = 3.5,
            Type = FlightType.International, FlightAirports = new List<FlightAirport>()
        };
        var flight5 = new Flight
        {
            Pilot = john, DepartureDateTime = new DateTime(2025, 9, 29, 12, 0, 0), Duration = 3.25,
            Type = FlightType.International, FlightAirports = new List<FlightAirport>()
        };

        // Brussels -> Antwerp
        // 26/09/2024 08:00
        // 1.5 hours
        // Domestic
        var flight1Departure = new FlightAirport { Flight = flight1, Airport = bru, Role = AirportRole.Departure };
        var flight1Arrival = new FlightAirport { Flight = flight1, Airport = anr, Role = AirportRole.Arrival };

        flight1.FlightAirports.Add(flight1Departure);
        flight1.FlightAirports.Add(flight1Arrival);
        eray.Flights.Add(flight1);

        // Dubai -> Istanbul
        // 27/09/2024 09:00
        // 2.5 hours
        // International
        var flight2Departure = new FlightAirport { Flight = flight2, Airport = dxb, Role = AirportRole.Departure };
        var flight2Arrival = new FlightAirport { Flight = flight2, Airport = iga, Role = AirportRole.Arrival };

        flight2.FlightAirports.Add(flight2Departure);
        flight2.FlightAirports.Add(flight2Arrival);

        // Brussels -> Dubai
        // 28/09/2024 10:00
        // 3.5 hours
        // Private
        var flight3Departure = new FlightAirport { Flight = flight3, Airport = bru, Role = AirportRole.Departure };
        var flight3Arrival = new FlightAirport { Flight = flight3, Airport = dxb, Role = AirportRole.Arrival };

        flight3.FlightAirports.Add(flight3Departure);
        flight3.FlightAirports.Add(flight3Arrival);

        // Antwerp -> Istanbul
        // 28/09/2024 11:00
        // 3.5 hours
        // International
        var flight4Departure = new FlightAirport { Flight = flight4, Airport = anr, Role = AirportRole.Departure };
        var flight4Arrival = new FlightAirport { Flight = flight4, Airport = iga, Role = AirportRole.Arrival };

        flight4.FlightAirports.Add(flight4Departure);
        flight4.FlightAirports.Add(flight4Arrival);

        // Istanbul -> Dubai
        // 28/09/2024 12:00
        // 3.5 hours
        // International
        var flight5Departure = new FlightAirport { Flight = flight5, Airport = iga, Role = AirportRole.Departure };
        var flight5Arrival = new FlightAirport { Flight = flight5, Airport = dxb, Role = AirportRole.Arrival };

        flight5.FlightAirports.Add(flight5Departure);
        flight5.FlightAirports.Add(flight5Arrival);

        // Accounts
        var accountEray = _context.Users.SingleOrDefault(u => u.UserName == "eray@kdg.be");
        var accountJohn = _context.Users.SingleOrDefault(u => u.UserName == "john@kdg.be");
        var accountMike = _context.Users.SingleOrDefault(u => u.UserName == "mike@kdg.be");


        flight1.Maintainer = accountEray;
        flight2.Maintainer = accountEray;
        flight3.Maintainer = accountJohn;
        flight4.Maintainer = accountJohn;
        flight5.Maintainer = accountMike;


        _context.Airports.AddRange(bru, iga, dxb, anr);
        _context.Flights.AddRange(flight1, flight2, flight3, flight4, flight5);
        _context.Pilots.AddRange(eray, bradpitt, arda, walid, john);
        _context.FlightAirports.AddRange(flight1Departure, flight1Arrival, flight2Departure, flight2Arrival,
            flight3Departure, flight3Arrival, flight4Departure, flight4Arrival, flight5Departure, flight5Arrival);

        _context.SaveChanges();
        _context.ChangeTracker.Clear();
    }
}