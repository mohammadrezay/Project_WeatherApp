using WeatherApp.Application.Interfaces;
using WeatherApp.Application.Queries;
using WeatherApp.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpClient<IWeatherService, OpenWeatherService>();
builder.Services.AddScoped<GetCityEnvironmentQuery>();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();