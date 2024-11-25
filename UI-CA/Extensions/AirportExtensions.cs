using FlightManagement.BL.Domain;
namespace FlightManagement.UI.CA.Extensions;


public static class AirportExtensions
{
    public static string ToStringExtension(this Airport airport)
    {
        return $"{airport.Name} | ID: {airport.AirportId} | {airport.Code} | {airport.Country} | Flights: {airport.Flights.Count}";
    }
}