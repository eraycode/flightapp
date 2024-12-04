using System.Text;
using FlightManagement.BL.Domain;
namespace FlightManagement.UI.CA.Extensions;


public static class AirportExtensions
{
    public static string ToStringExtension(this Airport airport)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Name: {airport.Name}");
        sb.AppendLine($"Country: {airport.Country}");
        sb.AppendLine($"Code: {airport.Code}");

        if (airport.Flights == null || airport.Flights.Count == 0)
        {
            sb.AppendLine("Flights: UNKNOWN");
        }
        else
        {
            sb.AppendLine("Flights: ");
            foreach (var flight in airport.Flights)
            {
                sb.AppendLine($"Flight ID: {flight.FlightId}, Type: {flight.Type}, Departure: {flight.DepartureDateTime}");
            }
        }

        return sb.ToString();
    }
}