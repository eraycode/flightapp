using FlightManagement.BL;
using Microsoft.AspNetCore.Mvc;

namespace FlightManagement.UI.MVC.Controllers;

// / Flight /<actionmethod>
public class AirportController : Controller
{
    private readonly IManager _flightManager;

    public AirportController(IManager flightManager)
    {
        _flightManager = flightManager;
    }
    public ViewResult Details(int id)
    {
        var airport = _flightManager.GetAirport(id);
        return View(airport);
    }
}