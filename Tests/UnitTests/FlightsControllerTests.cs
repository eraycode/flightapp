using FlightManagement.BL;
using FlightManagement.BL.Domain;
using FlightManagement.UI.MVC.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.UnitTests;

public class FlightsControllerTests
{
    [Fact]
    public void Details_Get_AsAuthorizedUser_ReturnsDetailsView_GivenValidAirportId()
    {
        // Arrange
        int validAirportId = 2;

        // mock dependencies
        var airportMgrMock = new Mock<IManager>();
        airportMgrMock.Setup(mgr => mgr.GetAirport(validAirportId))
            .Returns(new Airport()
            {
                AirportId = validAirportId, Name = "Zaventem Airport", Country = "Belgium", Code = "BRU"
            })
            .Verifiable(Times.Once);
        var airportController = new AirportController(airportMgrMock.Object);

        // Act
        var iActionResult = airportController.Details(validAirportId);

        // Assert
        var view = Assert.IsType<ViewResult>(iActionResult);
        Assert.Equal("Details", view.ViewName ?? nameof(AirportController.Details));
        airportMgrMock.VerifyAll();
    }

    [Fact]
    public void Details_Get_AsAuthorizedUser_ReturnsNotFoundView_GivenInvalidAirportId()
    {
        // Arrange
        int invalidAirportId = 99;

        // mock dependencies
        var airportMgrMock = new Mock<IManager>();
        airportMgrMock.Setup(mgr => mgr.GetAirport(invalidAirportId))
            .Returns((Airport)null)
            .Verifiable(Times.Once);
        var airportController = new AirportController(airportMgrMock.Object);

        // Act
        var iActionResult = airportController.Details(invalidAirportId);

        // Assert
        var view = Assert.IsType<NotFoundResult>(iActionResult);
        airportMgrMock.VerifyAll();
        ;
    }
}