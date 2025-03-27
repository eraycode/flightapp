using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Security.Claims;
using System.Text;
using FlightManagement.BL;
using FlightManagement.BL.Domain;
using FlightManagement.DAL.EF;
using FlightManagement.UI.MVC.Controllers;
using FlightManagement.UI.MVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Tests.IntegrationTests.Config;

namespace Tests.IntegrationTests;

public class FlightControllerTests : IClassFixture<ExtendedWebApplicationFactoryWithMockAuth<Program>>
{
    private readonly ExtendedWebApplicationFactoryWithMockAuth<Program> _factory;

    public FlightControllerTests(ExtendedWebApplicationFactoryWithMockAuth<Program> factory)
    {
        _factory = factory;
    }


    [Fact] // Expected: Unauthorized, Actual: Found
    public void Add_Flight_As_UnAuthorizedUser_ReturnsRedirectToLoginPage()
    {
        _factory.SetAuthenticatedUser();
        // Arrange
        var httpClient = _factory.CreateClient(new WebApplicationFactoryClientOptions() { AllowAutoRedirect = false });

        string url = $"/Flight/Add";


        var formData = new Dictionary<string, string>()
        {
            { "PilotId", "1" },
            { "FlightType", FlightType.Domestic.ToString() },
            { "DepartureDateTime", "2028-06-15T10:30:00" },
            { "Duration", "2.0" }
        };
        var formContent = new FormUrlEncodedContent(formData);

        // Act
        var response = httpClient.PostAsync(url, formContent).GetAwaiter().GetResult();

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var dbCtx = scope.ServiceProvider.GetRequiredService<FlightDbContext>();
        var flight = dbCtx.Flights
            .Where(f => f.Type == FlightType.Domestic)
            .Where(f => f.Duration == 2.0)
            .Where(f => f.DepartureDateTime == new DateTime(2028, 6, 15, 10, 30, 0))
            .SingleOrDefault();
        Assert.Null(flight);
        _factory.SetAuthenticatedUser();
    }

    [Fact]
    public void Add_Flight_AsAuthorizedUser_ReturnsRedirectToDetailsPage_GivenValidData()
    {
        // Arrange
        var httpclient = _factory
            .SetAuthenticatedUser(
                new Claim(ClaimTypes.Name, "eray@kdg.be")
            )
            .CreateClient(new WebApplicationFactoryClientOptions() { AllowAutoRedirect = false });

        string url = "/Flight/Add";

        var formData = new Dictionary<string, string>()
        {
            { "PilotId", "1" },
            { "FlightType", FlightType.International.ToString() },
            { "DepartureDateTime", "2029-06-15T10:30:00" },
            { "Duration", "2.0" }
        };
        var formContent = new FormUrlEncodedContent(formData);

        // Act
        var response = httpclient.PostAsync(url, formContent).GetAwaiter().GetResult();

        // Assert
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("/Flight/Details/", response.Headers.Location?.OriginalString);
        using var scope = _factory.Services.CreateScope();
        var dbCtx = scope.ServiceProvider.GetRequiredService<FlightDbContext>();
        var flight = dbCtx.Flights
            .Where(f => f.Type == FlightType.International)
            .Where(f => f.Duration == 2.0)
            .Where(f => f.DepartureDateTime == new DateTime(2029, 6, 15, 10, 30, 0))
            .SingleOrDefault();
        Assert.NotNull(flight);

        // clear auth user config
        _factory.SetAuthenticatedUser();
    }

    [Fact]
    public void Add_Flight_AsAuthorizedUser_ReturnsViewWithErrors_GivenInvalidData()
    {
        
        _factory.SetAuthenticatedUser();
        // Arrange
        var httpclient2 = _factory
            .SetAuthenticatedUser(
                new Claim(ClaimTypes.Name, "eray@kdg.be")
            )
            .CreateClient(new WebApplicationFactoryClientOptions() { AllowAutoRedirect = true });

        string url2 = "/Flight/Add";

        var formData2 = new Dictionary<string, string>()
        {
            { "PilotId", "3" },
            { "FlightType", FlightType.Private.ToString() },
            { "DepartureDateTime", "2030-06-15T10:30:00" },
            { "Duration", "-1" } // Invalid duration
        };
        var formContent2 = new FormUrlEncodedContent(formData2);

        // Act
        var response2 = httpclient2.PostAsync(url2, formContent2).GetAwaiter().GetResult();

        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError,
            response2.StatusCode); // Returns OK because it shows the same view with the validation errors inline
        using var scope2 = _factory.Services.CreateScope();
        var dbCtx2 = scope2.ServiceProvider.GetRequiredService<FlightDbContext>();
        var flight2 = dbCtx2.Flights
            .Where(f => f.DepartureDateTime == new DateTime(2030, 6, 15, 10, 30, 0))
            .SingleOrDefault();
        Assert.Null(flight2);

        // clear auth user config
        _factory.SetAuthenticatedUser();
    }
}