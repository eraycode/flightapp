using System.Text;
using FlightManagement.BL.Domain;

namespace FlightManagement.UI.CA.Extensions;

public static class FlightExtensions
{
    public static string ToStringExtension(this Flight flight)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Flight ID: {flight.FlightId}");
        sb.AppendLine($"Pilot: {(flight.Pilot != null ? flight.Pilot.Name : "UNKNOWN")}");
        sb.AppendLine($"Departure: {flight.DepartureDateTime}");
        sb.AppendLine($"Duration: {flight.Duration} hours");
        sb.AppendLine($"Type: {flight.Type}");

        if (flight.FlightAirports == null || flight.FlightAirports.Count == 0)
        {
            sb.AppendLine("Airports: UNKNOWN");
        }
        else
        {
            sb.AppendLine("Airports: ");
            var flightAirportsList = flight.FlightAirports.ToList();
            for (int i = 0; i < flightAirportsList.Count; i++)
            {
                var flightAirport = flightAirportsList[i];
                sb.Append($"{flightAirport.Airport.Name}, {flightAirport.Airport.Country}");
                if (i < flightAirportsList.Count - 1)
                {
                    sb.Append(" -> ");
                }

                sb.AppendLine();
            }
        }

        return sb.ToString();
    }
}