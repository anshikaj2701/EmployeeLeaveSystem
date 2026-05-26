using EmployeeLeave.API;
using Serilog;


var builder = WebApplication.CreateBuilder(args);
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();
var app = builder
    .ConfigureServices()
    .ConfigurePipeLine();
await app.ResetDatabaseAsync();

app.Run();
