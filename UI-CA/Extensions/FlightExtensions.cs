using FlightManagement.BL.Domain;

namespace FlightManagement.UI_CA.Extensions;

public static class FlightExtensions
{
    public static string getFlightSummary(this Flight flight)
    {
        return $"Flight {flight.FlightId} from {flight.Airports[0]} to {flight.Airports[1]} on {flight.DepartureDateTime}";
    }
}