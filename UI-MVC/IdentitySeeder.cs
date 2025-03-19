using Microsoft.AspNetCore.Identity;

namespace FlightManagement.UI.MVC;

public class IdentitySeeder
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<IdentityUser> _userManager;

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
        var admin = new IdentityUser
        {
            UserName = "admin@kdg.be",
            Email = "admin@kdg.be"
        };
        var adminResult = await _userManager.CreateAsync(admin, "Admin123!");
        if (adminResult.Succeeded) await _userManager.AddToRoleAsync(admin, "Admin");

        var users = new List<IdentityUser>
        {
            new() { UserName = "eray@kdg.be", Email = "eray@kdg.be" },
            new() { UserName = "john@kdg.be", Email = "john@kdg.be" },
            new() { UserName = "jane@kdg.be", Email = "jane@kdg.be" },
            new() { UserName = "mike@kdg.be", Email = "mike@kdg.be" },
            new() { UserName = "emma@kdg.be", Email = "emma@kdg.be" }
        };

        for (var i = 0; i < users.Count; i++)
            if (await _userManager.FindByEmailAsync(users[i].Email) == null)
            {
                var result = await _userManager.CreateAsync(users[i], "Test123!");
                await _userManager.AddToRoleAsync(users[i], "User");
            }
    }
}