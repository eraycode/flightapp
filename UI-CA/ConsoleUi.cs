using FlightManagement.BL;
using FlightManagement.BL.Domain;
namespace FlightManagement.UI_CA;

public class ConsoleUi
{
    private readonly IManager _flightManager;

    public ConsoleUi(IManager flightManager)
    {
        _flightManager = flightManager;
    }
    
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
        
        foreach (var airport in _flightManager.GetAllAirports())
        {
            Console.WriteLine(airport.ToString());
            Console.WriteLine("-------------");
        }
        Console.WriteLine("=============");
    }
    private void FilterAirportsByCountry()
    {
        var countries = _flightManager.GetAllAirports().Select(a => a.Country).Distinct().ToList(); // unieke landen
        Console.WriteLine("Available Countries:");
        Console.WriteLine("====================");
        foreach (string country in countries)
        {
            Console.WriteLine(country);
        }
        Console.WriteLine("====================");

        Console.WriteLine("Enter country: ");
        string selectedCountry = Console.ReadLine();

        if (!_flightManager.GetAllAirports().Any(a => a.Country.Equals(selectedCountry, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine($"No airports found in {selectedCountry}. Please enter a valid country.");
        }
        else
        {
            Console.WriteLine($"Airports in {selectedCountry}:");
            Console.WriteLine("=============================");
            foreach (var airport in _flightManager.GetAirportsByCountry(selectedCountry))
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
        foreach (var flight in _flightManager.GetAllFlights())
        {
            Console.WriteLine(flight.ToString());
            Console.WriteLine("-------------");
        }
    }

    private void ShowFlightsByTypeAndOrDate()
    {
        Console.WriteLine("Enter type (Domestic, International, Private) or leave blank: ");
        string typeInput = Console.ReadLine();

        FlightType? type = null;

        if (!string.IsNullOrEmpty(typeInput))
        {
            if (Enum.TryParse<FlightType>(typeInput, true, out FlightType parsedType))
            {
                type = parsedType;
            }
            else
            {
                Console.WriteLine("Invalid flight type. Please enter a valid type (Domestic, International, Private).");
                return;
            }
        }

        Console.WriteLine("Enter date (yyyy-MM-dd) or leave blank: ");
        string dateInput = Console.ReadLine();

        DateTime? date = null;
        if (!string.IsNullOrEmpty(dateInput))
        {
            if (DateTime.TryParse(dateInput, out DateTime parsedDate))
            {
                date = parsedDate;
            }
            else
            {
                Console.WriteLine("Invalid date format. Please enter a valid date (yyyy-MM-dd).");
                return;
            }
        }

        Console.WriteLine("Flights:");
        Console.WriteLine("========");
        var flights = _flightManager.GetAllFlights().ToList();
        
        if (!flights.Any(flight => (!type.HasValue || flight.Type == type.Value) && (!date.HasValue || flight.DepartureDate.Date == date.Value.Date)))
        {
            Console.WriteLine("No flights found matching the criteria.");
        }
        else
        {
            foreach (var flight in flights)
            {
                bool matchesType = !type.HasValue || flight.Type == type.Value;
                bool matchesDate = !date.HasValue || flight.DepartureDate.Date == date.Value.Date;

                if (matchesType && matchesDate)
                {
                    Console.WriteLine(flight.ToString());
                    Console.WriteLine("------------");
                }
            }
        }

    }
}