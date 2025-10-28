namespace WeatherApp.Domain.Entities
{
    public class CityEnvironmentInfo
    {
        public string City { get; private set; } = string.Empty;
        public double TemperatureCelsius { get; private set; }
        public double HumidityRatio { get; private set; }
        public double WindSpeedMeterPerSecond { get; private set; }
        public int AQI { get; private set; }
        public Dictionary<string, double> Pollutants { get; private set; } = new();
        public double Latitude { get; private set; }
        public double Longitude { get; private set; }
        public CityEnvironmentInfo(string city, double temperatureCelsius, double humidityRatio,
                                    double windSpeedMeterPerSecond, int aqi,
                                    Dictionary<string, double> pollutants, double latitude, double longitude)
        {
            City = city;
            TemperatureCelsius = temperatureCelsius;
            HumidityRatio = humidityRatio;
            WindSpeedMeterPerSecond = windSpeedMeterPerSecond;
            AQI = aqi;
            Pollutants = pollutants;
            Latitude = latitude;
            Longitude = longitude;
        }

    }
}
