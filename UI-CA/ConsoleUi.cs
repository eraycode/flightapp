using System.ComponentModel.DataAnnotations;
using FlightManagement.BL;
using FlightManagement.BL.Domain;
using FlightManagement.DAL;
using FlightManagement.UI.CA.Extensions;

namespace FlightManagement.UI.CA;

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
            try
            {
                int choice = ShowMenu();
                switch (choice)
                {
                    case 0:
                        return;
                    case 1:
                        ShowAllAirports();
                        break;
                    case 2:
                        FilterAirportsByCountry();
                        break;
                    case 3:
                        ShowAllFlights();
                        break;
                    case 4:
                        ShowFlightsByTypeAndOrDate();
                        break;
                    case 5:
                        AddFlight();
                        break;
                    case 6:
                        AddAirport();
                        break;
                    case 7:
                        AddAirportToFlight();
                        break;
                    case 8:
                        RemoveAirportFromFlight();
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
            catch (ValidationException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    private int ShowMenu()
    {
        Console.Clear();
        Console.WriteLine("What would you like to do?");
        Console.WriteLine("==========================");
        Console.WriteLine("0) Quit");
        Console.WriteLine("1) Show all airports");
        Console.WriteLine("2) Show all airports by country");
        Console.WriteLine("3) Show all flights");
        Console.WriteLine("4) Show flights by type and/or date");
        Console.WriteLine("5) Add a flight");
        Console.WriteLine("6) Add an airport");
        Console.WriteLine("7) Add airport to flight");
        Console.WriteLine("8) Remove airport from flight");
        Console.Write("Choice (0-6): ");

        string input = Console.ReadLine();
        if (!Int32.TryParse(input, out int choice) || choice < 0 || choice > 8)
        {
            throw new ValidationException("Invalid menu choice. Please enter a number between 0 and 6.");
        }

        return choice;
    }

    private void AddAirportToFlight()
    {
        Console.WriteLine("Which flight would you like to add an airport to?");
        Console.WriteLine("============");
        foreach (var flight in _flightManager.GetALlFlights())
        {
            Console.WriteLine($"[{flight.FlightId}] {flight.DepartureDateTime}");
            Console.WriteLine("-------------");
        }

        Console.WriteLine("Enter the flight ID to add an airport to: ");
        if (!Int32.TryParse(Console.ReadLine(), out int flightId))
        {
            Console.WriteLine("Invalid flight ID. Please enter a valid flight ID.");
            return;
        }

        Console.WriteLine("Choose an airport to add to flight " + flightId);
        foreach (var airport in _flightManager.GetAllAirportsWithFlights())
        {
            Console.WriteLine($"[{airport.AirportId}] {airport.Name}");
        }

        if (!Int32.TryParse(Console.ReadLine(), out int airportId))
        {
            Console.WriteLine("Invalid airport ID. Please enter a valid airport ID.");
            return;
        }

        Console.WriteLine("Choose the role of the airport (1 for Departure, 2 for Arrival): ");
        if (!Int32.TryParse(Console.ReadLine(), out int role) || role < 1 || role > 2)
        {
            Console.WriteLine("Invalid role. Please enter a valid role (1 for Departure, 2 for Arrival).");
            return;
        }

        _flightManager.AddFlightToAirport(flightId, airportId, role);
    }

    private void RemoveAirportFromFlight()
    {
        List<Flight> flights = _flightManager.GetALlFlights().ToList();

        Console.WriteLine("Which flight would you like to remove an airport from?");
        Console.WriteLine("============");
        for (int i = 1; i <= flights.Count; i++)
        {
            Console.WriteLine($"[{i}] {flights[i - 1].DepartureDateTime}");
        }

        Console.WriteLine("Enter the flight ID to remove an airport from: ");
        if (!Int32.TryParse(Console.ReadLine(), out int flightChoiceInput))
        {
            Console.WriteLine("Invalid flight ID. Please enter a valid flight ID.");
            return;
        }

        Flight flight = flights[flightChoiceInput - 1];

        List<Airport> airportsOfFlight = _flightManager.GetAirportsOfFlight(flight.FlightId).ToList();

        for (int i = 1; i <= airportsOfFlight.Count; i++)
        {
            Console.WriteLine($"[{i}] {airportsOfFlight[i - 1].Name}");
        }

        Console.WriteLine("Choose which airport to remove from flight: ");
        if (!Int32.TryParse(Console.ReadLine(), out int airportChoiceInput))
        {
            Console.WriteLine("Invalid airport ID. Please enter a valid airport ID.");
            return;
        }

        Airport airport = airportsOfFlight[airportChoiceInput - 1];

        _flightManager.RemoveFlightAirport(flight.FlightId, airport.AirportId);
        Console.WriteLine("Airport " + airport.Code + " removed from flight " + flight.FlightId + " successfully.");
    }

    private void ShowAllAirports()
    {
        Console.WriteLine("");
        Console.WriteLine("All Airports:");
        Console.WriteLine("=============");

        foreach (var airport in _flightManager.GetAllAirportsWithFlights())
        {
            Console.WriteLine(airport.ToStringExtension());
            Console.WriteLine("-------------");
        }
    }


    private void FilterAirportsByCountry()
    {
        List<Airport> airports = _flightManager.GetAllAirportsWithFlights().ToList();
        var countries = airports.Select(a => a.Country).ToList(); // unieke landen
        Console.WriteLine("Available Countries:");
        Console.WriteLine("====================");
        foreach (string country in countries)
        {
            Console.WriteLine(country);
        }

        Console.WriteLine("====================");

        Console.WriteLine("Enter country: ");
        string selectedCountry = Console.ReadLine();

        if (!airports.Any(a => a.Country.Equals(selectedCountry, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine($"No airports found in {selectedCountry}. Please enter a valid country.");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine($"Airports in {selectedCountry}:");
            Console.WriteLine("=============================");
            foreach (var airport in _flightManager.GetAirportsByCountry(selectedCountry))
            {
                Console.WriteLine(airport.ToStringExtension());
                Console.WriteLine("-------------");
            }
        }
    }

    private void ShowAllFlights()
    {
        Console.WriteLine("All Flights:");
        Console.WriteLine("============");
        foreach (var flight in _flightManager.GetAllFlightsWithPilot())
        {
            Console.WriteLine(flight.ToStringExtension());
            Console.WriteLine("-------------");
        }
    }

    public void ShowFlightsByTypeAndOrDate()
    {
        Console.WriteLine("Enter type (Domestic, International, Private) or leave blank: ");
        string typeInput = Console.ReadLine();

        FlightType? type = null;

        if (!string.IsNullOrEmpty(typeInput))
        {
            if (Enum.TryParse(typeInput, true, out FlightType parsedType))
            {
                type = parsedType;
            }
            else
            {
                Console.WriteLine("Invalid flight type. Please enter a valid type (Domestic, International, Private).");
                return;
            }
        }

        Console.WriteLine("Enter date (yyyy-MM-dd or yyyy-MM-dd HH:mm) or leave blank: ");
        string dateInput = Console.ReadLine();

        DateTime? date = null;
        if (!string.IsNullOrEmpty(dateInput))
        {
            string[] formats = { "yyyy-MM-dd", "yyyy-MM-dd HH:mm" };
            if (DateTime.TryParseExact(dateInput, formats, null, System.Globalization.DateTimeStyles.None,
                    out DateTime parsedDate))
            {
                date = parsedDate;
            }
            else
            {
                Console.WriteLine("Invalid date and/or time format.");
                return;
            }
        }

        if (type == null && date == null)
        {
            Console.WriteLine("No criteria provided, showing all flights:");
            _flightManager.GetAllFlightsWithPilot();
        }

        Console.WriteLine("--------");
        var foundFlights = _flightManager.GetFlightsByTypeAndOrDate(type, date);

        if (!foundFlights.Any())
        {
            Console.WriteLine("No flights found matching the criteria.");
        }
        else
        {
            foreach (var flight in foundFlights)
            {
                Console.WriteLine(flight.ToStringExtension());
                Console.WriteLine("------------");
            }
        }
    }

    public void AddFlight()
    {
        List<Pilot> pilots = _flightManager.GetAllPilots().ToList();
        List<Airport> airports = _flightManager.GetAllAirportsWithFlights().ToList();
        while (true)
        {
            try
            {
                Console.WriteLine("Available Pilots:");
                foreach (var pilot in pilots)
                {
                    Console.WriteLine($"ID: {pilot.PilotId}, Name: {pilot.Name}");
                }

                Console.WriteLine("Enter pilot ID: ");
                if (!Int32.TryParse(Console.ReadLine(), out int pilotId) || !pilots.Any(p => p.PilotId == pilotId))
                {
                    Console.WriteLine("Invalid pilot ID. Please enter a valid pilot ID.");
                    continue;
                }


                Console.WriteLine("Available Airports:");
                foreach (var airport in airports)
                {
                    Console.WriteLine($"ID: {airport.AirportId}, Name: {airport.Name}");
                }

                Console.WriteLine("Enter the ID of the first airport: ");
                if (!Int32.TryParse(Console.ReadLine(), out int airportOneId) ||
                    _flightManager.GetAirport(airportOneId) == null)
                {
                    Console.WriteLine("Invalid airport ID. Please enter a valid airport ID.");
                    continue;
                }

                Console.WriteLine("Enter the ID of the second airport: ");
                if (!Int32.TryParse(Console.ReadLine(), out int airportTwoId) ||
                    _flightManager.GetAirport(airportTwoId) == null)
                {
                    Console.WriteLine("Invalid airport ID. Please enter a valid airport ID.");
                    continue;
                }


                Console.WriteLine("Enter departure date (yyyy-MM-dd or yyyy-MM-dd HH:mm): ");
                string dateInput = Console.ReadLine();
                if (!DateTime.TryParse(dateInput, out DateTime departureDateTime))
                {
                    if (DateTime.TryParseExact(dateInput, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None,
                            out DateTime dateOnly))
                    {
                        departureDateTime = dateOnly;
                    }
                    else
                    {
                        Console.WriteLine("Invalid date format. Please enter a valid date.");
                        continue;
                    }
                }

                Console.WriteLine("Enter duration (hours) with a comma : ");
                if (!double.TryParse(Console.ReadLine(), out double duration))
                {
                    Console.WriteLine("Invalid duration. Please enter a valid number with a comma .");
                    continue;
                }


                Console.WriteLine("Enter flight type (Domestic, International, Private): ");
                FlightType flightType = (FlightType)Enum.Parse(typeof(FlightType), Console.ReadLine(), true);

                _flightManager.AddFlight(
                    pilots.Single(p => p.PilotId == pilotId),
                    departureDateTime,
                    duration,
                    flightType,
                    airportOneId,
                    airportTwoId);

                Console.WriteLine("Flight added successfully.");
                break;
            }
            catch (ValidationException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message.Replace("|", "\n")}"); // pipe is used in manager
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}. Please try again.");
            }
        }
    }

    public void AddAirport()
    {
        while (true)
        {
            try
            {
                Console.WriteLine("Enter airport name: ");
                string name = Console.ReadLine();

                Console.WriteLine("Enter country: ");
                string country = Console.ReadLine();

                Console.WriteLine("Enter airport code: ");
                string code = Console.ReadLine();

                _flightManager.AddAirport(name, country, code);
                Console.WriteLine($"Airport {name} added successfully.");
                break;
            }
            catch (ValidationException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message.Replace("|", "\n")}"); // pipe is used in manager
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}. Please try again.");
            }
        }
    }
}