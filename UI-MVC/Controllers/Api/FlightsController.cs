using FlightManagement.BL;
using FlightManagement.UI.MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace FlightManagement.UI.MVC.Controllers.Api;

[ApiController]
[Route("/api/flights/")]
public class FlightsController : ControllerBase
{
    private readonly IManager _manager;

    public FlightsController(IManager manager)
    {
        _manager = manager;
    }
}