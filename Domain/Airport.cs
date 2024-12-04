using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightManagement.BL.Domain;

public class Airport
{
    [Required(ErrorMessage = "Naam is verplicht")]
    [StringLength(50, ErrorMessage = "Naam mag maximaal 50 karakters bevatten")]
    public string Name { get; set; }
    [Key]
    public int AirportId { get;  set; }
    
    [RegularExpression("^[A-Z]{3}$", ErrorMessage = "Code moet exact 3 hoofdletters bevatten.")]
    public string Code { get;  set; }
    [Required(ErrorMessage = "Land is verplicht")]
    public string Country { get;  set; }
    
    //relatie property
    [NotMapped]
    public ICollection<Flight> Flights { get;  set; }
    
} 