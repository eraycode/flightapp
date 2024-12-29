using FlightManagement.BL.Domain;

namespace FlightManagement.UI.MVC.Models.Dto;

public class FlightDto
{
    public int Id { get; set; }
    public string Type { get; set; }
    public DateTime DepartureDateTime { get; set; }
    public double Duration { get; set; }
}