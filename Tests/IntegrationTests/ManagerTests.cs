using System.ComponentModel.DataAnnotations;
using System.Text;
using FlightManagement.BL;
using FlightManagement.BL.Domain;
using FlightManagement.DAL.EF;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Tests.IntegrationTests.Config;

namespace Tests.IntegrationTests;

public class ManagerTests : IClassFixture<ExtendedWebApplicationFactoryWithMockAuth<Program>>
{
    private readonly ExtendedWebApplicationFactoryWithMockAuth<Program> _factory;

    public ManagerTests(ExtendedWebApplicationFactoryWithMockAuth<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public void AddAirport_ReturnsNewAirportObject()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var flightManager = scope.ServiceProvider.GetRequiredService<IManager>();

        // Act
        var airportName = "Test Airport";
        var airportCountry = "Test Country";
        var airportCode = "TST";
        Airport airport = flightManager.AddAirport(airportName, airportCountry, airportCode);

        // Assert
        Assert.NotNull(airport);
        Assert.Equal(airportName, airport.Name);
        Assert.Equal(airportCountry, airport.Country);
        Assert.Equal(airportCode, airport.Code);

        var dbCtx = scope.ServiceProvider.GetRequiredService<FlightDbContext>();
        Assert.NotNull(dbCtx.Airports.Find(airport.AirportId));
    }

    [Fact]
    public void AddAirport_ThrowsException_WhenCodeIsInvalid()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var flightManager = scope.ServiceProvider.GetRequiredService<IManager>();

        // Act
        var airportName = "Test Airport";
        var airportCountry = "Test Country";
        var airportCode = "Tst"; // not three uppercase letters
        var addAction = () => flightManager.AddAirport(airportName, airportCountry, airportCode);

        // Act & Assert
        Assert.Throws<ValidationException>(addAction);
    }

    [Fact]
    public void UpdateFlight_UpdatesFlightDetails()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var flightManager = scope.ServiceProvider.GetRequiredService<IManager>();
        var dbCtx = scope.ServiceProvider.GetRequiredService<FlightDbContext>();
        
        Flight flight = flightManager.GetFlightWithAirports(1);

        // Act
        flight.Duration = 3.0;
        flightManager.UpdateFlight(flight);

        // Assert
        var updatedFlight = dbCtx.Flights.Find(flight.FlightId);
        Assert.NotNull(updatedFlight);
        Assert.Equal(3.0, updatedFlight.Duration);
    }

    [Fact]
    public void UpdateFlight_ThrowsException_WhenDurationIsInvalid()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var flightManager = scope.ServiceProvider.GetRequiredService<IManager>();
        var dbCtx = scope.ServiceProvider.GetRequiredService<FlightDbContext>();

        var flight = new Flight
        {
            Type = FlightType.International,
            DepartureDateTime = DateTime.Now,
            Duration = 2.5,
            Maintainer = new IdentityUser { UserName = "testuser" },
            Pilot = dbCtx.Pilots.First()
        };
        dbCtx.Flights.Add(flight);
        dbCtx.SaveChanges();

        // Act
        flight.Duration = -1.0;
        var updateAction = () => flightManager.UpdateFlight(flight);

        // Act & Assert
        Assert.Throws<ValidationException>(updateAction);
    }
}