using AspNetCoreLiveMonitoring.Extensions;
using FlightManagement.BL;
using FlightManagement.DAL;
using FlightManagement.DAL.EF;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();
builder.Services.AddControllers();
builder.Services.AddDbContext<FlightDbContext>(dbContextOptionsBuilder =>
{
    dbContextOptionsBuilder.UseSqlite("Data Source=../../../../FlightManagementDb_EFCodeFirst.db");
});
builder.Services.AddScoped<IRepository, EFRepository>();
builder.Services.AddScoped<IManager, Manager>();
builder.Services.AddControllersWithViews();
builder.Services.AddLiveMonitoring();


var app = builder.Build();

using (var scope = app.Services.CreateScope()) 
{
    var appDbContext = scope.ServiceProvider.GetService<FlightDbContext>();
    if (appDbContext.CreateDatabase(true))
    {
        FlightManagement.DAL.EF.DataSeeder.Seed(appDbContext);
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

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();