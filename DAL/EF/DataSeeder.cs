using FlightManagement.BL.Domain;

namespace FlightManagement.DAL.EF;

public static class DataSeeder
{
    public static void Seed(FlightDbContext context)
    {
        // Test data + id's geinitialiseerd
        Pilot pilot1 = new Pilot { PilotId = 1, Name = "Eray Zati", Age = 19, FlightHours = 100 };
        Pilot pilot2 = new Pilot { PilotId = 2, Name = "Brad Pitt", Age = 28, FlightHours = 800 };
        Pilot pilot3 = new Pilot { PilotId = 3, Name = "Arda Güler", Age = 19, FlightHours = 400 };
        
        Airport ap1 = new Airport { Name = "Brussels Airport", AirportId = 1, Country = "Belgium", Code = "BRU", Flights = new List<Flight>() };
        Airport ap2 = new Airport { Name = "Istanbul Airport", AirportId = 2, Country = "Turkey", Code = "IGA", Flights = new List<Flight>()  };
        Airport ap3 = new Airport { Name = "Dubai Airport", AirportId = 3, Country = "United Arab Emirates", Code = "DXB", Flights = new List<Flight>()  };
        Airport ap4 = new Airport { Name = "Antwerpen Airport", AirportId = 4, Country = "Belgium", Code = "ANR", Flights = new List<Flight>()  };

        Flight flight1 = new Flight { FlightId = 1, Pilot = pilot3, DepartureDateTime = new DateTime(2024, 9, 26, 8, 0, 0), Duration = 1.5, Type = FlightType.Domestic, Airports = new List<Airport>() };
        Flight flight2 = new Flight { FlightId = 2, Pilot = pilot2, DepartureDateTime = new DateTime(2024, 9, 27, 9, 0, 0), Duration = 2.5, Type = FlightType.International, Airports = new List<Airport>() };
        Flight flight3 = new Flight { FlightId = 3, Pilot = pilot1, DepartureDateTime = new DateTime(2024, 9, 28, 10, 0, 0), Duration = 3.5, Type = FlightType.Private, Airports = new List<Airport>() };
        Flight flight4 = new Flight { FlightId = 4, Pilot = pilot2, DepartureDateTime = new DateTime(2024, 9, 28, 11, 0, 0), Duration = 3.5, Type = FlightType.International, Airports = new List<Airport>() };
                
        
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
        
       
        context.Airports.Add(ap1);
        context.Airports.Add(ap2);
        context.Airports.Add(ap3);
        context.Airports.Add(ap4);
        
        context.Flights.Add(flight1);
        context.Flights.Add(flight2);
        context.Flights.Add(flight3);
        context.Flights.Add(flight4);
        
        context.Pilots.Add(pilot1);
        context.Pilots.Add(pilot2);
        context.Pilots.Add(pilot3);
        
        context.SaveChanges();
        context.ChangeTracker.Clear();
    }
}