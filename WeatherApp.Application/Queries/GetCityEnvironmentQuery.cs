using WeatherApp.Domain.Entities;
using WeatherApp.Application.Interfaces;
using System.Threading.Tasks;

namespace WeatherApp.Application.Queries
{
    public class GetCityEnvironmentQuery
    {
        private readonly IWeatherService _weatherService;
        public GetCityEnvironmentQuery(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }
        public async Task<CityEnvironmentInfo?> ExecuteAsync(string city)
        {
            return await _weatherService.GetCityEnvironmentAsync(city);
        }
    }
}
