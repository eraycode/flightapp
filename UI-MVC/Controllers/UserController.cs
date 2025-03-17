using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FlightManagement.UI.MVC.Controllers;

public class UserController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public UserController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> LogIn(string account, string password, string submit)
    {
        if (submit == "register")
        {
            var user = new IdentityUser(account);
            
            var createdUser = await _userManager.CreateAsync(user, password);
            
        }

        
            /*var claims = new List<Claim>() {
                new Claim(ClaimTypes.Name, username)
            };
            var userIdentity = new ClaimsIdentity(claims, "Cookies");
            var userPrincipal = new ClaimsPrincipal(userIdentity);
            await this.HttpContext.SignInAsync(userPrincipal);
            return RedirectToAction("Index", "Home");*/
            
            var result = await _signInManager.PasswordSignInAsync(account, password, false, false);
            return View();
    }

        public async Task<IActionResult> LogOut()
        {
            await this.HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }