using FlightManagement.BL;
using FlightManagement.BL.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlightManagement.UI.MVC.Controllers.Api;

[ApiController]
[Route("/api/pilots")]
public class PilotsController : ControllerBase
{
    private readonly IManager _manager;

    public PilotsController(IManager manager)
    {
        _manager = manager;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Pilot>> GetAllPilots()
    {
        var pilots = _manager.GetAllPilots();
        if (pilots == null || !pilots.Any())
            return NoContent();

        return Ok(pilots);
    }

    [Authorize]
    [HttpPost]
    public IActionResult AddPilot(Pilot pilot)
    {
        try
        {
            _manager.AddPilot(pilot.Name, pilot.Age, pilot.FlightHours);
            return StatusCode(StatusCodes.Status201Created);
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Failed to add pilot");
        }
    }
}