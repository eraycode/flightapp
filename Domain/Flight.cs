using System.ComponentModel.DataAnnotations.Schema;

namespace FlightManagement.BL.Domain;
using System.ComponentModel.DataAnnotations;
public class Flight : IValidatableObject
{
    // Navigation properties
    [Key]
    public int FlightId { get;  set; }
    
    [Required(ErrorMessage = "Flight needs at least 2 airports")]
    [MinLength(2, ErrorMessage = "Flight needs at least 2 airports")]
    
    [NotMapped]
    // FlightExtension gebruikt indexgebaseerde toegang tot deze lijst, daarom geen ICollection
    public ICollection<Airport> Airports { get; set; }
    
    [Required(ErrorMessage = "Flight needs a pilot")]
    [NotMapped]
    public Pilot Pilot { get; set; }

    // Scalar properties
    public DateTime DepartureDateTime { get; set; }
    
    [Range(0, double.MaxValue, ErrorMessage = "Duration must be a positive number")]
    public double Duration { get; set; }
    
    [Required(ErrorMessage = "Flight needs a type (Domestic, International, Private)")]
    public FlightType Type { get; set; }

   

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();
        if (DepartureDateTime < DateTime.Now)
        {
            errors.Add(new ValidationResult("Departure date must be in the future",
                new string[] { nameof(DepartureDateTime) }));
        }
        return errors;
    }
    
    
}