using System.Text.Json.Serialization;
using AspNetCoreLiveMonitoring.Extensions;
using FlightManagement.BL;
using FlightManagement.BL.Domain;
using FlightManagement.DAL;
using FlightManagement.DAL.EF;
using FlightManagement.UI.MVC;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);
//var connectionString = builder.Configuration.GetConnectionString("FlightDbContextConnection") ?? throw new InvalidOperationException("Connection string 'FlightDbContextConnection' not found.");

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();
builder.Services.AddControllers();
builder.Services.AddDbContext<FlightDbContext>(dbContextOptionsBuilder =>
{
    dbContextOptionsBuilder.UseSqlite("Data Source=../FlightManagementDb_EFCodeFirst.db");
}); 
builder.Services.AddScoped<IRepository, EFRepository>();
builder.Services.AddScoped<IManager, Manager>();
builder.Services.AddControllersWithViews()
    .AddXmlDataContractSerializerFormatters()
    .AddJsonOptions(options => { options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve; });
;
builder.Services.AddLiveMonitoring();

// Authenticatie
// builder.Services.AddAuthentication("Cookies")
//    .AddCookie("Cookies");

// ASP .N ET IDENTITY
/*builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultUI()
    .AddDefaultTokenProviders();*/

builder.Services.AddDefaultIdentity<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<FlightDbContext>();

builder.Services.AddScoped<SignInManager<IdentityUser>>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Administrator", policy => policy.RequireRole("Admin"));
});
builder.Services.ConfigureApplicationCookie(cfg =>
{
    cfg.Events.OnRedirectToLogin += ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api"))
        {
            ctx.Response.StatusCode = 401;
        }

        return Task.CompletedTask;
    };

    cfg.Events.OnRedirectToAccessDenied += ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api"))
        {
            ctx.Response.StatusCode = 403;
        }

        return Task.CompletedTask;
    };
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var appDbContext = scope.ServiceProvider.GetService<FlightDbContext>();
    
    const bool dropDatabase = true;
    if (dropDatabase)
        appDbContext.Database.EnsureDeleted();
    bool isDbCreated = appDbContext.Database.EnsureCreated();
    if (isDbCreated)
    {
        var userManager = scope.ServiceProvider.GetService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetService<RoleManager<IdentityRole>>();
        IdentitySeeder identitySeeder = new IdentitySeeder(userManager, roleManager);
        await identitySeeder.SeedAsync();
        FlightManagement.DAL.EF.DataSeeder dataSeeder = new FlightManagement.DAL.EF.DataSeeder(appDbContext);
        dataSeeder.Seed();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAndMapLiveMonitoring();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();