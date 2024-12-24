using FlightManagement.BL.Domain;

namespace FlightManagement.DAL.EF;

public static class DataSeeder
{
    public static void Seed(FlightDbContext context)
    {
        Pilot pilot1 = new Pilot { PilotId = 1, Name = "Eray Zati", Age = 19, FlightHours = 100, Flights = new List<Flight>() };
        Pilot pilot2 = new Pilot { PilotId = 2, Name = "Brad Pitt", Age = 28, FlightHours = 800, Flights = new List<Flight>() };
        Pilot pilot3 = new Pilot { PilotId = 3, Name = "Arda Güler", Age = 19, FlightHours = 400, Flights = new List<Flight>() };
        Pilot pilot4 = new Pilot { PilotId = 4, Name = "Walid ElYahyaoui", Age = 20, FlightHours = 200, Flights = new List<Flight>() };
        Pilot pilot5 = new Pilot { PilotId = 5, Name = "Jens Van den Broeck", Age = 21, FlightHours = 300, Flights = new List<Flight>() };

        Airport bru = new Airport
        {
            Name = "Brussels Airport", AirportId = 1, Country = "Belgium", Code = "BRU",
            FlightAirports = new List<FlightAirport>()
        };
        Airport iga = new Airport
        {
            Name = "Istanbul Airport", AirportId = 2, Country = "Turkey", Code = "IGA",
            FlightAirports = new List<FlightAirport>()
        };
        Airport dxb = new Airport
        {
            Name = "Dubai Airport", AirportId = 3, Country = "United Arab Emirates", Code = "DXB",
            FlightAirports = new List<FlightAirport>()
        };
        Airport anr = new Airport
        {
            Name = "Antwerpen Airport", AirportId = 4, Country = "Belgium", Code = "ANR",
            FlightAirports = new List<FlightAirport>()
        };

        Flight flight1 = new Flight
        {
            FlightId = 1, Pilot = pilot3, DepartureDateTime = new DateTime(2024, 9, 26, 8, 0, 0), Duration = 1.5,
            Type = FlightType.Domestic, FlightAirports = new List<FlightAirport>()
        };
        Flight flight2 = new Flight
        {
            FlightId = 2, Pilot = pilot2, DepartureDateTime = new DateTime(2024, 9, 27, 9, 0, 0), Duration = 2.5,
            Type = FlightType.International, FlightAirports = new List<FlightAirport>()
        };
        Flight flight3 = new Flight
        {
            FlightId = 3, Pilot = pilot1, DepartureDateTime = new DateTime(2024, 9, 28, 10, 0, 0), Duration = 3.5,
            Type = FlightType.Private, FlightAirports = new List<FlightAirport>()
        };
        Flight flight4 = new Flight
        {
            FlightId = 4, Pilot = pilot4, DepartureDateTime = new DateTime(2024, 9, 28, 11, 0, 0), Duration = 3.5,
            Type = FlightType.International, FlightAirports = new List<FlightAirport>()
        };
        Flight flight5 = new Flight
        {
            FlightId = 5, Pilot = pilot5, DepartureDateTime = new DateTime(2024, 9, 29, 12, 0, 0), Duration = 3.25,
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
        pilot1.Flights.Add(flight1);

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

        context.Airports.AddRange(bru, iga, dxb, anr);
        context.Flights.AddRange(flight1, flight2, flight3, flight4, flight5);
        context.Pilots.AddRange(pilot1, pilot2, pilot3, pilot4, pilot5);
        context.FlightAirports.AddRange(flight1Departure, flight1Arrival, flight2Departure, flight2Arrival, flight3Departure, flight3Arrival, flight4Departure, flight4Arrival, flight5Departure, flight5Arrival);

        context.SaveChanges();
        context.ChangeTracker.Clear();
    }
}