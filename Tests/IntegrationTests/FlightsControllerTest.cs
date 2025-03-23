using System.Net;
using System.Security.Claims;
using FlightManagement.BL;
using FlightManagement.BL.Domain;
using FlightManagement.DAL.EF;
using FlightManagement.UI.MVC.Controllers;
using FlightManagement.UI.MVC.Controllers.Api;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Tests.IntegrationTests.Config;

public class FlightsControllerTest : IClassFixture<ExtendedWebApplicationFactoryWithMockAuth<Program>>
{
    private readonly ExtendedWebApplicationFactoryWithMockAuth<Program> _factory;

    public FlightsControllerTest(ExtendedWebApplicationFactoryWithMockAuth<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public void UpdateDuration_UserNotAuthenticated_ReturnsUnauthorized()
    {
        int flightId = 1; // duration of 1.5 in db

        // Arrange
        var httpClient = _factory.CreateClient(new WebApplicationFactoryClientOptions() { AllowAutoRedirect = false });

        string url = $"/api/flights/{flightId}/update-duration/2.0";

        // Act
        var response = httpClient.PutAsync(url, null).GetAwaiter().GetResult();

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var dbCtx = scope.ServiceProvider.GetRequiredService<FlightDbContext>();
        var flight = dbCtx.Flights
            .Where(f => f.FlightId == flightId)
            .Where(f => f.Duration.Equals(2.0))
            .SingleOrDefault();
        Assert.Null(flight);
    }


    [Fact]
    public async Task UpdateDuration_WithValidMaintainer_UpdatesFlight()
    {
        // Arrange
        var flight = new Flight { FlightId = 1, Duration = 1.5, Maintainer = new IdentityUser("eray@kdg.be") };

        var flightManagerMock = new Mock<IManager>();
        flightManagerMock.Setup(m => m.GetFlightWithAirports(1)).Returns(flight);
        var userManagerMock = new Mock<UserManager<IdentityUser>>(
            Mock.Of<IUserStore<IdentityUser>>(), null, null, null, null, null, null, null, null);
        userManagerMock.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(new IdentityUser("eray@kdg.be"));

        var controller = new FlightsController(flightManagerMock.Object, userManagerMock.Object);
        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.Name, "eray@kdg.be")
        }, "mockAuthType"));
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };

        // Act
        var result = await controller.UpdateDuration(1, 3);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        flightManagerMock.Verify(m => m.UpdateFlight(It.Is<Flight>(f => f.FlightId == 1 && f.Duration.Equals(3))),
            Times.Once);
        Assert.Equal("Flight duration updated successfully", okResult.Value);
        _factory.SetAuthenticatedUser();
    }

    [Fact]
    public async Task UpdateDuration_AsAdmin_UpdatesAnyFlight()
    {
        // Arrange
        var adminUser = new IdentityUser { UserName = "admin@kdg.be" };
        var flight = new Flight { FlightId = 2, Duration = 2.0, Maintainer = new IdentityUser("emma@kdg.be") };

        var flightManagerMock = new Mock<IManager>();
        flightManagerMock.Setup(m => m.GetFlightWithAirports(2)).Returns(flight);

        var userManagerMock = new Mock<UserManager<IdentityUser>>(
            Mock.Of<IUserStore<IdentityUser>>(), null, null, null, null, null, null, null, null);
        userManagerMock.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(adminUser);

        var controller = new FlightsController(flightManagerMock.Object, userManagerMock.Object);
        var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Name, "admin@kdg.be"),
            new Claim(ClaimTypes.Role, "Admin")
        }, "mockAuthType"));
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };

        // Act
        var result = await controller.UpdateDuration(2, 4.5);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        flightManagerMock.Verify(m => m.UpdateFlight(It.Is<Flight>(f => f.FlightId == 2 && f.Duration.Equals(4.5))),
            Times.Once);
        Assert.Equal("Flight duration updated successfully", okResult.Value);
        _factory.SetAuthenticatedUser();
    }
}