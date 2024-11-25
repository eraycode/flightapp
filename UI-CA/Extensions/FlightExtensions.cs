using FlightManagement.BL.Domain;

namespace FlightManagement.UI.CA.Extensions;

public static class FlightExtensions
{
    public static string ToStringExtension(this Flight flight)
    {
        if (flight.Airports.Count == 0)
        {
            return $"Flight {flight.FlightId}\nNo airports specified\nDeparts at {flight.DepartureDateTime}\nDuration: {flight.Duration} hours\nType: {flight.Type}";
        }

        string stopsAt = flight.Airports.Count > 2 ? $" {flight.Airports[1].Name} => " : string.Empty;
        int lastIndex = flight.Airports.Count - 1;
        return $"Flight {flight.FlightId}\n{flight.Airports[0].Name} => {stopsAt} {flight.Airports[lastIndex].Name}\nDeparts at {flight.DepartureDateTime}\nDuration: {flight.Duration} hours\nType: {flight.Type}";
    }
    
}