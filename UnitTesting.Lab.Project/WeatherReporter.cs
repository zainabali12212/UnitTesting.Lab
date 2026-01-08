
namespace UnitTesting.Lab.Project;

public class WeatherServiceException : Exception { }

public interface IWeatherService
{
    int GetTemperature(string city);
    string GetWindConditions(string city);
    void LogRequest(string city);
}
public class WeatherReporter
{
    private readonly IWeatherService _weatherService;
    public WeatherReporter(IWeatherService weatherService) => _weatherService = weatherService;

    public string GetReport(string city)
    {
        try
        {
            _weatherService.LogRequest(city);
            int tempCelsius = _weatherService.GetTemperature(city);
            string wind = _weatherService.GetWindConditions(city);

            string report = tempCelsius switch
            {
                < 0 => $"Brrr! It's freezing in {city} at {tempCelsius}°C.",
                < 20 => $"It's cool in {city} at {tempCelsius}°C.",
                _ => $"It's warm in {city} at {tempCelsius}°C."
            };

            return $"{report} with {wind}.";
        }
        catch (WeatherServiceException)
        {
            return $"Unable to get weather report for {city}.";
        }
    }
}
