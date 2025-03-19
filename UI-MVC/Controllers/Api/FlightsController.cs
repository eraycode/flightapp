using FlightManagement.BL;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FlightManagement.UI.MVC.Controllers.Api;

[ApiController]
[Route("/api/flights/")]
public class FlightsController : ControllerBase
{
    private readonly IManager _flightManager;
    private readonly UserManager<IdentityUser> _userManager;

    public FlightsController(IManager flightManager, UserManager<IdentityUser> userManager)
    {
        _flightManager = flightManager;
        _userManager = userManager;
    }

    [HttpPut("{flightId:int}/update-duration/{newDuration:double}")]
    public async Task<IActionResult> UpdateDuration(int flightId, double newDuration)
    {
        if (!User.Identity.IsAuthenticated) return Unauthorized("User is not logged in");
        
        var flight = _flightManager.GetFlightWithAirports(flightId);
        if (flight == null) return NotFound("Flight not found");

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Forbid("You are not authorized to update this flight");

        if (User.IsInRole("Admin") || flight.Maintainer?.UserName == user.UserName)
        {
            flight.Duration = newDuration;
            _flightManager.UpdateFlight(flight);
        }
            
        

        return Ok("Flight duration updated successfully");
    }
}