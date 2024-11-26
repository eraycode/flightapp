using FlightManagement.BL.Domain;

namespace FlightManagement.DAL.EF;

public static class DataSeeder
{
    public static void Seed(FlightDbContext context)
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