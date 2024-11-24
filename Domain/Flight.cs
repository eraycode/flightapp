namespace FlightManagement.BL.Domain;
using System.ComponentModel.DataAnnotations;
public class Flight : IValidatableObject
{
    // relatie properties
    public int FlightId { get;  set; }
    
    //[Required(ErrorMessage = "Flight needs at least 2 airports")]
    //[MinLength(2, ErrorMessage = "Flight needs at least 2 airports")]
    public IList<Airport> Airports { get; set; } = new List<Airport>();
    
    [Required(ErrorMessage = "Flight needs a pilot")]
    public Pilot Pilot { get; set; }

    // class properties
    [Required(ErrorMessage = "Flight needs a departure date")]
    public DateTime DepartureDateTime { get; set; }
    
    [Required(ErrorMessage = "Flight needs a duration")]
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

    public override string ToString()
    {
        if (Airports.Count == 0)
        {
            return $"Flight {FlightId}\nNo airports specified\nDeparts at {DepartureDateTime}\nDuration: {Duration} hours\nType: {Type}";
        }

        string stopsAt = Airports.Count > 2 ? $" {Airports[1].Name} => " : string.Empty;
        int lastIndex = Airports.Count - 1;
        return $"Flight {FlightId}\n{Airports[0].Name} => {stopsAt} {Airports[lastIndex].Name}\nDeparts at {DepartureDateTime}\nDuration: {Duration} hours\nType: {Type}";
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        List<ValidationResult> errors = new List<ValidationResult>();
        if (DepartureDateTime < DateTime.Now)
        {
            errors.Add(new ValidationResult("Vertrekdatum kan niet in het verleden liggen",
                new string[] { nameof(DepartureDateTime) }));
        }
        return errors;
    }
    
    
}