using System.ComponentModel.DataAnnotations.Schema;

namespace FlightManagement.BL.Domain;

public class Pilot
{
    public int PilotId { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public decimal? FlightHours { get; set; }
    
    [NotMapped]
    public ICollection<Flight> Flights { get; set; }
}