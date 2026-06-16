using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using SolarMonitor.Models;

namespace SolarMonitor.Services;

public class WeatherService
{
    private readonly HttpClient _httpClient;

    public WeatherService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<WeatherResponse> GetWeatherAsync(double latitude, double longitude)
    {
        try
        {
            var url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m,weathercode";
            var response = await _httpClient.GetStringAsync(url);
            return JsonSerializer.Deserialize<WeatherResponse>(response);
        }
        catch
        {
            return null;
        }
    }

    public async Task<UvResponse> GetUvIndexAsync(double latitude, double longitude)
    {
        try
        {
            var url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current=uv_index";
            var response = await _httpClient.GetStringAsync(url);
            return JsonSerializer.Deserialize<UvResponse>(response);
        }
        catch
        {
            return null;
        }
    }
    
    // Convert Open-Meteo weathercode to text description
    public string GetWeatherDescription(int weatherCode)
    {
        return weatherCode switch
        {
            0 => "Cielo despejado",
            1 or 2 or 3 => "Parcialmente nublado",
            45 or 48 => "Niebla",
            51 or 53 or 55 => "Llovizna",
            61 or 63 or 65 => "Lluvia",
            71 or 73 or 75 => "Nieve",
            80 or 81 or 82 => "Chubascos",
            95 or 96 or 99 => "Tormenta eléctrica",
            _ => "Desconocido"
        };
    }
}
