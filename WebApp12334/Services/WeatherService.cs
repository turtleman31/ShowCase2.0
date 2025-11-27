using System.Net.Http.Json;

namespace WebApp12334.Services;

public class WeatherService
{
    private readonly HttpClient _http;

    public WeatherService(HttpClient http)
    {
        _http = http;
    }

    public async Task<WeatherResponse?> GetWeatherAsync(double latitude, double longitude)
    {
        try
        {
            // Open-Meteo API (Free, no key required)
            string url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m,weather_code,wind_speed_10m&hourly=temperature_2m,precipitation_probability&daily=weather_code,temperature_2m_max,temperature_2m_min&timezone=auto";
            return await _http.GetFromJsonAsync<WeatherResponse>(url);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching weather: {ex.Message}");
            return null;
        }
    }
}

public class WeatherResponse
{
    public CurrentUnits current_units { get; set; }
    public Current current { get; set; }
}

public class CurrentUnits
{
    public string temperature_2m { get; set; }
    public string wind_speed_10m { get; set; }
}

public class Current
{
    public string time { get; set; }
    public int interval { get; set; }
    public double temperature_2m { get; set; }
    public int weather_code { get; set; }
    public double wind_speed_10m { get; set; }
}
