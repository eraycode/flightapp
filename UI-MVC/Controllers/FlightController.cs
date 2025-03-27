using FlightManagement.BL;
using FlightManagement.UI.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FlightManagement.UI.MVC.Controllers;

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

    [Authorize]
    [HttpGet]
    public ViewResult Add()
    {
        var pilots = _flightManager.GetAllPilots();
        var model = new NewFlightViewModel
        {
            Pilots = new SelectList(pilots, "PilotId", "Name")
        };
        return View(model);
    }

    [Authorize]
    [HttpPost]
    public IActionResult Add(NewFlightViewModel newFlightViewModel)
    {
        if (!ModelState.IsValid)
        {
            var pilots = _flightManager.GetAllPilots();
            newFlightViewModel.Pilots = new SelectList(pilots, "PilotId", "Name");
            return View(newFlightViewModel);
        }

        try
        {
            var selectedPilot = _flightManager.GetPilotById(newFlightViewModel.PilotId);
            if (selectedPilot == null)
            {
                ModelState.AddModelError(nameof(newFlightViewModel.PilotId), "Invalid pilot selected");
                var pilots = _flightManager.GetAllPilots();
                newFlightViewModel.Pilots = new SelectList(pilots, "PilotId", "Name");
                return View(newFlightViewModel);
            }

            var createdFlight = _flightManager.AddFlight(selectedPilot, newFlightViewModel.FlightType,
                newFlightViewModel.DepartureDateTime, newFlightViewModel.Duration);
            createdFlight.Maintainer = _flightManager.GetMaintainer(User.Identity?.Name);
            _flightManager.UpdateFlight(createdFlight);

            return RedirectToAction("Details", "Flight", new { id = createdFlight.FlightId });
        } 
        catch (Exception e)
        {
            ModelState.AddModelError(string.Empty, e.Message);
            var pilots = _flightManager.GetAllPilots();
            newFlightViewModel.Pilots = new SelectList(pilots, "PilotId", "Name");
            return View(newFlightViewModel);
        }
       
    }
}