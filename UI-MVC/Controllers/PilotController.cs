using FlightManagement.BL;
using Microsoft.AspNetCore.Mvc;

namespace FlightManagement.UI.MVC.Controllers;

public class PilotController : Controller
{
    public ViewResult Index()
    {
        return View();
    }
}