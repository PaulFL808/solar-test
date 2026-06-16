using System.Text.Json.Serialization;

namespace SolarMonitor.Models;

public class WeatherResponse
{
    [JsonPropertyName("current")]
    public CurrentWeather? Current { get; set; }
}

public class CurrentWeather
{
    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; set; }

    [JsonPropertyName("weathercode")]
    public int WeatherCode { get; set; }
}

public class UvResponse
{
    [JsonPropertyName("current")]
    public CurrentUv? Current { get; set; }
}

public class CurrentUv
{
    [JsonPropertyName("uv_index")]
    public double UvIndex { get; set; }
}
