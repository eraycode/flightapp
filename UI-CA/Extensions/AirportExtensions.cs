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

        if (airport.FlightAirports == null || airport.FlightAirports.Count == 0)
        {
            sb.AppendLine("Flights: UNKNOWN");
        }
        else
        {
            sb.AppendLine("Flights: ");
            foreach (var flightAirport in airport.FlightAirports)
            {
                sb.AppendLine(
                    $"ID: {flightAirport.Flight.FlightId} | Pilot: {flightAirport.Flight.Pilot.Name} | {flightAirport.Flight.Type} | Departs at {flightAirport.Flight.DepartureDateTime}");
            }
        }

        return sb.ToString();
    }
}