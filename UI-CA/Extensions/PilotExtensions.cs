using System.Text;
using FlightManagement.BL.Domain;

namespace FlightManagement.UI.CA.Extensions;

public static class PilotExtensions
{
    public static string ToStringExtension(this Pilot pilot)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Id: {pilot.PilotId}");
        sb.AppendLine($"Name: {pilot.Name}");
        sb.AppendLine($"Age: {pilot.Age}");
        sb.AppendLine($"FlightHours: {pilot.FlightHours}");

        if (pilot.Flights == null || pilot.Flights.Count == 0)
        {
            sb.AppendLine("Flights: UNKNOWN");
        }
        else
        {
            sb.AppendLine("Flights: ");
            foreach (var flight in pilot.Flights)
            {
                sb.AppendLine(
                    $"Flight ID: {flight.FlightId}, Type: {flight.Type}, Departure: {flight.DepartureDateTime}");
            }
        }

        return sb.ToString();
    }
}