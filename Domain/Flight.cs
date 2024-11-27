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
    public IList<Airport> Airports { get; set; } = new List<Airport>();
    
    [Required(ErrorMessage = "Flight needs a pilot")]
    public Pilot Pilot { get; set; }

    // Scalar properties
    public DateTime DepartureDateTime { get; set; }
    
    [Range(0, double.MaxValue, ErrorMessage = "Duration must be a positive number")]
    public double Duration { get; set; }
    
    [Required(ErrorMessage = "Flight needs a type (Domestic, International, Private)")]
    public FlightType Type { get; set; }

    public Flight(int flightId, Pilot pilot, DateTime departureDateTime, double duration, FlightType type)
    {
        FlightId = flightId;
        Pilot = pilot;
        DepartureDateTime = departureDateTime;
        Duration = duration;
        Type = type;
    }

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