using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using WeatherApp.Application.Interfaces;
using WeatherApp.Domain.Entities;
using System.Threading.Tasks;

namespace WeatherApp.Infrastructure.Services
{
    public class OpenWeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        public OpenWeatherService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config[("OpenWeather:ApiKey")] ?? throw new Exception("OpenWeather:ApiKey");
        }
        public async Task<CityEnvironmentInfo> GetCityEnvironmentAsync(string city)
        {
            try
            {
                var weatherUrl = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric";
                var weatherData = await _httpClient.GetFromJsonAsync<WeatherData>(weatherUrl);
                if (weatherData == null) return null;

                var lat = weatherData.coord.lat;
                var lon = weatherData.coord.lon;

                var airUrl = $"https://api.openweathermap.org/data/2.5/air_pollution?lat={lat}&lon={lon}&appid={_apiKey}";
                var airData = await _httpClient.GetFromJsonAsync<AirData>(airUrl);

                return new CityEnvironmentInfo(
                    weatherData.name,
                    weatherData.main.temp,
                    weatherData.main.humidity,
                    weatherData.wind.speed,
                    airData?.list.FirstOrDefault()?.main.aqi ?? 0,
                    airData?.list.FirstOrDefault()?.components ?? new(),
                    lat,
                    lon
                );
            }
            catch(HttpRequestException ex)
            {
                Console.WriteLine($"[OpenWeatherService] HTTP error: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[OpenWeatherService] Unexpected error: {ex.Message}");
                return null;
            }
        }
        private class WeatherData
        {
            public Coord coord { get; set; }
            public Main main { get; set; }
            public Wind wind { get; set; }
            public string name { get; set; }
        }
        private class Coord { public double lon { get; set; } public double lat { get; set; } }
        private class Main { public double temp { get; set; } public int humidity { get; set; } }
        private class Wind { public double speed { get; set; } }
        private class AirData { public List<AirItem> list { get; set; } }
        private class AirItem { public AirMain main { get; set; } public Dictionary<string, double> components { get; set; } }
        private class AirMain { public int aqi { get; set; } }
    }
}
