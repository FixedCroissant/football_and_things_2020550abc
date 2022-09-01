//Make sure we get everything custom
using FootballWebAPI;
using FootballWebAPI.Models;
//Services
using FootballWebAPI.Services;
using Microsoft.EntityFrameworkCore;

//Loads appsetings.
var builder = WebApplication.CreateBuilder(args);

//Add Startup
var startup = new Startup(builder.Configuration);
// calling ConfigureServices method within Startup.CS
startup.ConfigureServices(builder.Services);


//var ServerPortTest = 4200;

//var mytest = Environment.SetEnvironmentVariable("SERVER_PORT", "4200");

//Adjust port
//Adjust for Docker.
//If null, we have 4200; backup will be 1000.
//int portNumber = Environment.GetEnvironmentVariable("SERVER_PORT") == null ? 3000 : 80;

//Adjust port number
//builder.WebHost.ConfigureKestrel(options => options.ListenLocalhost(portNumber));

//add services to DI container
var services = builder.Services;

//Add ArenaService
//Not using interface.
services.AddScoped<ArenaService>();

//Add DB context for application, created on main folder.
//Removed
//services.AddDbContext<DataContext>();




// Add services to the container.
builder.Services.AddControllers();


//Initialize Application.
var app = builder.Build();

//Use configuration
startup.Configure(app);


//Configure HTTP request pipeline
{
    // global cors policy1
    app.UseCors(x => x
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader());

    // global error handler
    //app.UseMiddleware<ErrorHandlerMiddleware>();

    app.MapControllers();
}

app.Run();