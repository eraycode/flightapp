using System.ComponentModel.DataAnnotations;
using FlightManagement.BL.Domain;

namespace FlightManagement.UI.MVC.Models;

public class NewFlightViewModel : IValidatableObject
{
    [Required]
    public FlightType FlightType { get; set; }
    [Required]
    public DateTime DepartureDateTime { get; set; }
    [Required]
    public double Duration { get; set; }
    
    public Pilot Pilot { get; set; }
    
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