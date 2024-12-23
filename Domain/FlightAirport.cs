using System.ComponentModel.DataAnnotations;

namespace FlightManagement.BL.Domain;

public class FlightAirport
{
    [Key]
    public Flight Flight { get; set; }
    
    [Key]
    public Airport Airport { get; set; }
    
    // Departure | Arrival
    public AirportRole Role { get; set; }
    
}