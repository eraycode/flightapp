using FlightManagement.BL.Domain;

namespace FlightManagement.DAL.EF;

public static class DataSeeder
{
    public static void Seed(FlightDbContext context)
    {
        
        Pilot pilot1 = new Pilot { PilotId = 1, Name = "Eray Zati", Age = 19, FlightHours = 100 };
        Pilot pilot2 = new Pilot { PilotId = 2, Name = "Brad Pitt", Age = 28, FlightHours = 800 };
        Pilot pilot3 = new Pilot { PilotId = 3, Name = "Arda Güler", Age = 19, FlightHours = 400 };
        Pilot pilot4 = new Pilot { PilotId = 4, Name = "Walid ElYahyaoui", Age = 20, FlightHours = 200 };
        Pilot pilot5 = new Pilot { PilotId = 5, Name = "Jens Van den Broeck", Age = 21, FlightHours = 300 };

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
            FlightId = 1, Pilot = pilot3, DepartureDateTime = new DateTime(2024, 9, 26, 8, 0, 0), Duration = 1.5,
            Type = FlightType.Domestic, Airports = new List<FlightAirport>()
        };
        Flight flight2 = new Flight
        {
            FlightId = 2, Pilot = pilot2, DepartureDateTime = new DateTime(2024, 9, 27, 9, 0, 0), Duration = 2.5,
            Type = FlightType.International, Airports = new List<FlightAirport>()
        };
        Flight flight3 = new Flight
        {
            FlightId = 3, Pilot = pilot1, DepartureDateTime = new DateTime(2024, 9, 28, 10, 0, 0), Duration = 3.5,
            Type = FlightType.Private, Airports = new List<FlightAirport>()
        };
        Flight flight4 = new Flight
        {
            FlightId = 4, Pilot = pilot4, DepartureDateTime = new DateTime(2024, 9, 28, 11, 0, 0), Duration = 3.5,
            Type = FlightType.International, Airports = new List<FlightAirport>()
        };
        Flight flight5 = new Flight
        {
            FlightId = 4, Pilot = pilot5, DepartureDateTime = new DateTime(2024, 9, 28, 12, 0, 0), Duration = 3.5,
            Type = FlightType.International, Airports = new List<FlightAirport>()
        };


        // Brussels -> Antwerp
        // 26/09/2024 08:00
        // 1.5 hours
        // Domestic
        flight1.Airports.Add(new FlightAirport { Flight = flight1, Airport = bru, Role = AirportRole.Departure });
        flight1.Airports.Add(new FlightAirport { Flight = flight1, Airport = anr, Role = AirportRole.Arrival });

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
        flight3.Airports.Add(new FlightAirport { Flight = flight3, Airport = bru, Role = AirportRole.Departure });
        flight3.Airports.Add(new FlightAirport { Flight = flight3, Airport = dxb, Role = AirportRole.Arrival });

        // Antwerp -> Istanbul
        // 28/09/2024 11:00
        // 3.5 hours
        // International
        flight4.Airports.Add(new FlightAirport { Flight = flight4, Airport = anr, Role = AirportRole.Departure });
        flight4.Airports.Add(new FlightAirport { Flight = flight4, Airport = iga, Role = AirportRole.Arrival });

        // Istanbul -> Dubai
        // 28/09/2024 12:00
        // 3.5 hours
        // International
        flight5.Airports.Add(new FlightAirport { Flight = flight5, Airport = iga, Role = AirportRole.Departure });
        flight5.Airports.Add(new FlightAirport { Flight = flight5, Airport = dxb, Role = AirportRole.Arrival });

        context.Airports.AddRange(bru, iga, dxb, anr);
        context.Flights.AddRange(flight1, flight2, flight3, flight4);
        context.Pilots.AddRange(pilot1, pilot2, pilot3);

        context.SaveChanges();
        context.ChangeTracker.Clear();
    }
}