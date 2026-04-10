using Maintenance.WebAPI.Services;
using Microsoft.OpenApi.Models;
using CarRental.Common.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IRepairHistoryService, FakeRepairHistoryService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Maintenance.WebAPI",
        Version = "v1"
    });
});

var usageCounts = new Dictionary<string, int>();
builder.Services.AddSingleton(usageCounts);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();