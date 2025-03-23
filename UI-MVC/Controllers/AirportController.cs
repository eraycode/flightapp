using FlightManagement.BL;
using Microsoft.AspNetCore.Mvc;

namespace FlightManagement.UI.MVC.Controllers;

public class AirportController : Controller
{
    private readonly IManager _flightManager;

    public AirportController(IManager flightManager)
    {
        _flightManager = flightManager;
    }

    public IActionResult Details(int id)
    {
        var airport = _flightManager.GetAirport(id);
        if (airport == null)
        {
            return NotFound();
        }

        return View(airport);
    }
}