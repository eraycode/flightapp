using FlightManagement.BL.Domain;
using Microsoft.AspNetCore.Identity;

namespace FlightManagement.UI.MVC;

public class IdentitySeeder
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public IdentitySeeder(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task SeedAsync()
    { 
        // rollen
        var adminRole = new IdentityRole("Admin");
        var adminRoleResult = await _roleManager.CreateAsync(adminRole);
        
        var userRole = new IdentityRole("User");
        await _roleManager.CreateAsync(userRole);

        // admin gebruiker
        var admin = new IdentityUser()
        {
            UserName = "admin@kdg.be",
            Email = "admin@kdg.be"
        };
        var adminResult = await _userManager.CreateAsync(admin, "admin");
        await _userManager.AddToRoleAsync(admin, "Admin");

        var eray = new IdentityUser()
        {
            UserName = "eray@kdg.be",
            Email = "eray@kdg.be"
        };

        var result = await _userManager.CreateAsync(eray, "Test123!");
    }
}