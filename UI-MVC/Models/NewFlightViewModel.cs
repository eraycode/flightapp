using System.ComponentModel.DataAnnotations;
using FlightManagement.BL.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FlightManagement.UI.MVC.Models;

public class NewFlightViewModel : IValidatableObject
{
    [Required] public FlightType FlightType { get; set; }
    [Required] public DateTime DepartureDateTime { get; set; } = DateTime.Now;
    [Required] [Range(0, double.MaxValue)] public double Duration { get; set; }
    [Required] public int PilotId { get; set; }

    public SelectList Pilots { get; set; }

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