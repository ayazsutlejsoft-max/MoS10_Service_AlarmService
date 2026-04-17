using Mos10_AlarmService;
using Microsoft.Extensions.Hosting.WindowsServices;

var options = new WebApplicationOptions
{
    Args = args,
    ContentRootPath = WindowsServiceHelpers.IsWindowsService() ? AppContext.BaseDirectory : default
};
var builder = WebApplication.CreateBuilder(options);

// Add services to the container.
//builder.Services.AddSingleton<IHostedService, Worker>();
builder.Services.AddHostedService<Worker>();
builder.Services.AddControllers();
builder.Host.UseWindowsService();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();
var startup = new Mos10_AlarmService.Startup(builder.Configuration);
// Configure the HTTP request pipeline.

app.Urls.Add("http://localhost:5150");

app.UseWebSockets();

app.UseAuthorization();

app.MapControllers();

startup.Configure(app);

app.Run();
