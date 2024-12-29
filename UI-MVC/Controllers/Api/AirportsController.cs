using FlightManagement.BL;
using FlightManagement.BL.Domain;
using FlightManagement.UI.MVC.Models.Dto;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FlightManagement.UI.MVC.Controllers.Api;

[ApiController]
[Route("/api/airports/")]
public class AirportsController : ControllerBase
{
    private readonly IManager _manager;

    public AirportsController(IManager manager)
    {
        _manager = manager;
    }

    [HttpPost("{airportId}/add-flight")]
    public ActionResult<FlightAirportDto> AddFlightToAirport(int airportId, FlightAirportDto flightAirportDto)
    {
        Console.WriteLine("-------------------------");
        Console.WriteLine("-------------------------");
        Console.WriteLine("-------------------------");
        Console.WriteLine("-------------------------");
        Console.WriteLine("-------------------------");
         Console.WriteLine("AddFlightToAirport failed");
         Console.WriteLine("-------------------------");
         Console.WriteLine("-------------------------");
         Console.WriteLine("-------------------------");
         Console.WriteLine("-------------------------");
        try
        {
            _manager.AddFlightToAirport(flightAirportDto.FlightId, airportId, flightAirportDto.Role);
            
            return Ok();
        } 
        catch (Exception e)
        {
            return BadRequest("Failed to add flight to airport in Controller");
        }
    }
    
    [HttpGet("{airportId}/available-flights")]
    public ActionResult<FlightDto> GetAvailableFlightsForAirport(int airportId)
    {
        var flights = _manager.GetAvailableFlightsForAirport(airportId);
        if (flights == null || !flights.Any())
        {
            return NoContent();
        }

        return Ok(flights.Select(f => new FlightDto()
        {
            Id = f.FlightId,
            DepartureDateTime = f.DepartureDateTime,
            Duration = f.Duration,
            Type = f.Type.ToString()
        }));
    }

    [HttpGet("{airportId}/flights")]
    public IActionResult GetFlightsForAirport(int airportId)
    {
        var flights = _manager.GetFlightsOfAirport(airportId);
        if (flights == null || !flights.Any())
        {
            return NoContent();
        }

        return Ok(flights.Select(f => new FlightDto()
        {
            DepartureDateTime = f.DepartureDateTime,
            Duration = f.Duration,
            Type = f.Type.ToString()
        }));
    }
}