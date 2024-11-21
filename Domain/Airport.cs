using System.ComponentModel.DataAnnotations;

namespace FlightManagement.BL.Domain;

public class Airport
{
    [Required(ErrorMessage = "Naam is verplicht")]
    [StringLength(50, ErrorMessage = "Naam mag maximaal 50 karakters bevatten")]
    public string Name { get; private set; }
    public int AirportId { get;  set; }
    
    [RegularExpression("^[A-Z]{3}$", ErrorMessage = "Code moet exact 3 hoofdletters bevatten.")]
    public string Code { get; private set; }
    [Required(ErrorMessage = "Land is verplicht")]
    public string Country { get; private set; }
    
    //relatie property
    public ICollection<Flight> Flights { get; private set; } = new List<Flight>();
    
    public Airport(string name, int airportId, string country, string code)
    {
        Name = name;
        AirportId = airportId;
        Country = country;
        Code = code;
    }
    
    public override string ToString()
    {
        return $"{Name} | ID: {AirportId} | {Code} | {Country} | Flights: {Flights.Count}";
    }
} 