using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightManagement.BL.Domain;

public class Airport
{
    [Required]
    [StringLength(50)]
    public string Name { get; set; }
    [Key]
    public int AirportId { get;  set; }
    
    [RegularExpression("^[A-Z]{3}$")]
    public string Code { get;  set; }
    [Required]
    public string Country { get;  set; }
    
    //relatie property
    [NotMapped]
    public ICollection<Flight> Flights { get;  set; }
    
} 