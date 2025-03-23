using FlightManagement.BL;
using FlightManagement.UI.MVC.Controllers.Api;
using FlightManagement.UI.MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.UnitTests;

public class AirportsControllerTests
{
    [Fact]
    public void AddFlightToAirport_ReturnsOkResult_WhenFlightIsAddedSuccessfully()
    {
        // Arrange
        var mockManager = new Mock<IManager>();
        var controller = new AirportsController(mockManager.Object);
        var flightAirportDto = new FlightAirportDto { FlightId = 1, Role = 1 };
        int airportId = 1;

        // Act
        var result = controller.AddFlightToAirport(airportId, flightAirportDto);

        // Assert
        var okResult = Assert.IsType<OkResult>(result);
        mockManager.Verify(m => m.AddFlightToAirport(flightAirportDto.FlightId, airportId, flightAirportDto.Role),
            Times.Once);
    }

    [Fact]
    public void AddFlightToAirport_ReturnsBadRequest_WhenExceptionIsThrown()
    {
        // Arrange
        var mockManager = new Mock<IManager>();
        var controller = new AirportsController(mockManager.Object);
        var flightAirportDto = new FlightAirportDto { FlightId = 1, Role = 2 };
        int airportId = 1;

        mockManager.Setup(m => m.AddFlightToAirport(flightAirportDto.FlightId, airportId, flightAirportDto.Role))
            .Throws(new Exception("Test exception"));

        // Act
        var result = controller.AddFlightToAirport(airportId, flightAirportDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Failed to add flight to airport in Controller: Test exception", badRequestResult.Value);
        mockManager.Verify(m => m.AddFlightToAirport(flightAirportDto.FlightId, airportId, flightAirportDto.Role),
            Times.Once);
    }
}