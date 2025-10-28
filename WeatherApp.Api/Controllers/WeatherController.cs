using Microsoft.AspNetCore.Mvc;
using WeatherApp.Application.Queries;

namespace WeatherApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private readonly GetCityEnvironmentQuery _query;
        public WeatherController(GetCityEnvironmentQuery query)
        {
            _query = query;
        }
        [HttpGet("{city}")]
        public async Task<IActionResult> GetWeather(string city)
        {
            var result = await _query.ExecuteAsync(city);
            if(result == null)
                return NotFound("City not found or API error.");
            return Ok(result);
        }
    }
}
