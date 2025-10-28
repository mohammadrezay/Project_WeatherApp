using WeatherApp.Domain.Entities;
using System.Threading.Tasks;

namespace WeatherApp.Application.Interfaces
{
    public interface IWeatherService
    {
        Task<CityEnvironmentInfo?> GetCityEnvironmentAsync(string city);
    }
}
