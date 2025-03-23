using System.ComponentModel.DataAnnotations;
using FlightManagement.BL;
using FlightManagement.BL.Domain;
using FlightManagement.DAL;
using FlightManagement.UI.MVC.Controllers;
using FlightManagement.UI.MVC.Controllers.Api;
using FlightManagement.UI.MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.UnitTests;

public class ManagerTests
{
    [Fact]
    public void AddFlight_CallsCreateFlight_WithCorrectParameters()
    {
        // Arrange
        var mockRepo = new Mock<IRepository>();
        var manager = new Manager(mockRepo.Object);

        var pilot = new Pilot { PilotId = 1, Name = "Eray KdG" };
        var flightType = FlightType.Domestic;
        var departureDateTime = new DateTime(2025, 6, 15, 10, 30, 0);
        var duration = 2.0;
        var airportOneId = 1;
        var airportTwoId = 2;

        var airportOne = new Airport { AirportId = airportOneId, Name = "Airport One" };
        var airportTwo = new Airport { AirportId = airportTwoId, Name = "Airport Two" };

        mockRepo.Setup(r => r.ReadAirport(airportOneId)).Returns(airportOne);
        mockRepo.Setup(r => r.ReadAirport(airportTwoId)).Returns(airportTwo);

        // Act
        var flight = manager.AddFlight(pilot, departureDateTime, duration, flightType, airportOneId, airportTwoId);

        // Assert
        mockRepo.Verify(r => r.CreateFlight(It.Is<Flight>(f =>
            f.Pilot == pilot &&
            f.Type == flightType &&
            f.DepartureDateTime == departureDateTime &&
            f.Duration.Equals(duration) &&
            f.FlightAirports.Count == 2 &&
            f.FlightAirports.ElementAt(0).Airport == airportOne &&
            f.FlightAirports.ElementAt(1).Airport == airportTwo
        )), Times.Once);
    }

    [Fact]
    public void AddFlight_ThrowsValidationException_WhenPilotIsNull()
    {
        // Arrange
        var mockRepo = new Mock<IRepository>();
        var manager = new Manager(mockRepo.Object);

        var flightType = FlightType.Domestic;
        var departureDateTime = new DateTime(2025, 6, 15, 10, 30, 0);
        var duration = 2.0;
        var airportOneId = 1;
        var airportTwoId = 2;

        // Act & Assert
        Assert.Throws<ValidationException>(() =>
            manager.AddFlight(null, departureDateTime, duration, flightType, airportOneId, airportTwoId));
        mockRepo.VerifyAll();
    }

    [Fact]
    public void UpdateFlight_UpdatesFlightDetails()
    {
        // Arrange
        var mockRepo = new Mock<IRepository>();
        var manager = new Manager(mockRepo.Object);

        var flight = new Flight
        {
            FlightId = 1,
            Duration = 2.0,
            Pilot = new Pilot { PilotId = 1, Name = "Eray KdG" },
            DepartureDateTime = new DateTime(2025, 6, 15, 10, 30, 0)
        };

        // Act
        manager.UpdateFlight(flight);

        // Assert
        mockRepo.VerifyAll();
    }

    [Fact]
    public void UpdateFlight_ThrowsException_WhenFlightIsNull()
    {
        // Arrange
        var mockRepo = new Mock<IRepository>();
        var manager = new Manager(mockRepo.Object);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => manager.UpdateFlight(null));
        mockRepo.VerifyAll();
    }

    [Fact]
    public void UpdateFlight_ThrowsValidationException_WhenDurationIsInvalid()
    {
        // Arrange
        var mockRepo = new Mock<IRepository>();
        var manager = new Manager(mockRepo.Object);

        var flight = new Flight { FlightId = 1, Duration = -1.0 };

        // Act & Assert
        Assert.Throws<ValidationException>(() => manager.UpdateFlight(flight));
        mockRepo.VerifyAll();
    }
}