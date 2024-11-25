using FlightManagement.BL.Domain;

namespace FlightManagement.UI.CA.Extensions;

public static class PilotExtensions
{
    public static string ToStringExtension(this Pilot pilot)
    {
        return $"Id: {pilot.PilotId}\nName: {pilot.Name}\nAge: {pilot.Age}\nFlightHours: {pilot.FlightHours}";
    }
}