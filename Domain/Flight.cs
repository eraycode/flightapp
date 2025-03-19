using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace FlightManagement.BL.Domain;

public class Flight : IValidatableObject
{
    [Key] public int FlightId { get; set; }

    [MaxLength(2)] public ICollection<FlightAirport> FlightAirports { get; set; }

    [Required] public Pilot Pilot { get; set; }

    [Required] public DateTime DepartureDateTime { get; set; }

    [Range(0, double.MaxValue)] public double Duration { get; set; }

    [Required] public FlightType Type { get; set; }

    public IdentityUser Maintainer { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var errors = new List<ValidationResult>();
        if (DepartureDateTime < DateTime.Now)
            errors.Add(new ValidationResult("Departure date must be in the future",
                new[] { nameof(DepartureDateTime) }));

        return errors;
    }
}