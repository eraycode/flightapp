using System.Globalization;
using FlightManagement.BL;
using FlightManagement.BL.Domain;
using FlightManagement.UI.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace FlightManagement.UI.MVC.Controllers;

// / Flight /<actionmethod>
public class FlightController : Controller
{
    private readonly IManager _flightManager;

    public FlightController(IManager flightManager)
    {
        _flightManager = flightManager;
    }

    public ViewResult Index()
    {
        var flights = _flightManager.GetAllFlights();
        return View(flights);
    }

    public ViewResult Details(int id)
    {
        var flight = _flightManager.GetFlightWithAirports(id);
        return View(flight);
    }

    [HttpGet]
    public ViewResult Add()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Add(NewFlightViewModel newFlightViewModel)
    {
        if (ModelState.IsValid)
        {
            return View(newFlightViewModel);
        }

        if (!Enum.TryParse<FlightType>(newFlightViewModel.FlightType.ToString(), out FlightType parsedFlightType))
        {
            ModelState.AddModelError(nameof(newFlightViewModel.FlightType), "Invalid flight type");
            return View(newFlightViewModel);
        }
        
        _flightManager.AddFlight(newFlightViewModel.FlightType, newFlightViewModel.DepartureDateTime,
            newFlightViewModel.Duration);
        
        return RedirectToAction("Index");
        
    }
}