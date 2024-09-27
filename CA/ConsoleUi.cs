namespace CA;

public class ConsoleUi
{
    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("What would you like to do?");
            Console.WriteLine("==========================");
            Console.WriteLine("0) Quit");
            Console.WriteLine("1) Show all airports"); // eerste type
            Console.WriteLine("2) Show all airports by country" ); // tweede type met criterium van string Country
            Console.WriteLine("3) Show all flights"); // tweede type
            Console.WriteLine("4) Show flights by type and/or date"); // tweede type met criterium van type Enum (FlightType) en/of DateTime (DepartureDate)
            Console.Write("Choice (0-4): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "0":
                    return;
                case "1":
                    ShowAllAirports();
                    break;
                case "2":
                    FilterAirportsByCountry();
                    break;
                case "3":
                    ShowAllFlights();
                    break;
                case "4":
                    ShowFlightsByTypeAndOrDate();
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    
    private void ShowAllAirports()
    {
        Console.WriteLine("");
        Console.WriteLine("All Airports:");
        Console.WriteLine("=============");
        foreach (Airport airport in Program.Airports)
        {
            Console.Write("* ");
            Console.WriteLine(airport.ToString());
            Console.WriteLine("-------------");
        }
    }
    private void FilterAirportsByCountry()
    {
        var countries = Program.Airports.Select(a => a.Country).Distinct().ToList(); // unieke landen 
        Console.WriteLine("Available Countries:");
        Console.WriteLine("====================");
        foreach (string country in countries)
        {
            Console.WriteLine(country);
        }
        Console.WriteLine("====================");

        Console.WriteLine("Enter country: ");
        string selectedCountry = Console.ReadLine();

        Console.WriteLine($"Airports in {selectedCountry}:");
        Console.WriteLine("=============================");
        foreach (var airport in Program.Airports)
        {
            if (airport.Country == selectedCountry)
            {
                Console.WriteLine(airport.ToString());
                Console.WriteLine("-------------");
            }
        }
    }

    private void ShowAllFlights()
    {
        Console.WriteLine("All Flights:");
        Console.WriteLine("============");
        foreach (var flight in Program.Flights)
        {
            Console.WriteLine(flight.ToString());
            Console.WriteLine("------------");
        }
    }

    private void ShowFlightsByTypeAndOrDate()
    {
        Console.WriteLine("Enter type (Domestic, International, Private) or leave blank: ");
        string typeString = Console.ReadLine();
        
        FlightType? type = null; 

        if (!string.IsNullOrEmpty(typeString))
        {
            if (Enum.TryParse<FlightType>(typeString, true, out FlightType parsedType))
            {
                type = parsedType; // als het succesvol lukt
            }
            else
            {
                Console.WriteLine("Invalid flight type. Please enter a valid type (Domestic, International, Private).");
            }
        }

        Console.WriteLine("Enter date (yyyy-MM-dd) or leave blank: ");
        string dateString = Console.ReadLine();
        
        DateTime? date = null;  // Nullable DateTime to allow for null if parsing fails
        if (!string.IsNullOrEmpty(dateString))
        {
            if (DateTime.TryParse(dateString, out DateTime parsedDate))
            {
                date = parsedDate; // als het succesvol lukt
            }
            else
            {
                Console.WriteLine("Invalid date format. Please enter a valid date ( yyyy-mm-dd).");
            }
        }
        
        Console.WriteLine("Flights:");
        Console.WriteLine("========");
        foreach (var flight in Program.Flights)
        {
            bool matchesType = !type.HasValue || flight.Type == type.Value; // als het type niet null is, dan moet het overeenkomen met de waarde van de flight
            bool matchesDate = !date.HasValue || flight.DepartureDate.Date == date.Value.Date; // als de datum niet null is, dan moet het overeenkomen met de waarde van de flight

            if (matchesType && matchesDate)
            {
                Console.WriteLine(flight.ToString());
                Console.WriteLine("------------");
            }
        }
    }
}