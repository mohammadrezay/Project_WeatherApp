using Xunit;
using Moq;
using WeatherApp.Application.Interfaces;
using WeatherApp.Domain.Entities;
using WeatherApp.Api.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WeatherApp.Tests
{
    public class WeatherControllerTests
    {
        [Fact]
        public async Task Get_ReturnsOk_WithCityEnvironmentInfo()
        {
            // Arrange
            var mockService = new Mock<IWeatherService>();
            var fakeData = new CityEnvironmentInfo(
                "Tehran", 25, 40, 3.5, 1, new Dictionary<string, double> { { "PM2.5", 10 } }, 35.7, 51.4
            );
            mockService.Setup(s => s.GetCityEnvironmentAsync("Tehran"))
                       .ReturnsAsync(fakeData);

            var controller = new WeatherController((Application.Queries.GetCityEnvironmentQuery)mockService.Object);

            // Act
            var result = await controller.GetWeather("Tehran");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CityEnvironmentInfo>(okResult.Value);
            Assert.Equal("Tehran", returnValue.City);
            Assert.Equal(25, returnValue.TemperatureCelsius);
        }
        [Fact]
        public async Task Get_ReturnsNotFound_WhenCityNotFound()
        {
            // Arrange
            var mockService = new Mock<IWeatherService>();
            mockService.Setup(s => s.GetCityEnvironmentAsync("UnknownCity"))
                       .ReturnsAsync((CityEnvironmentInfo?)null);

            var controller = new WeatherController((Application.Queries.GetCityEnvironmentQuery)mockService.Object);

            // Act
            var result = await controller.GetWeather("UnknownCity");

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
