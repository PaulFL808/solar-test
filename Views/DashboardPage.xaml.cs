using Microsoft.Maui.Controls;
using SolarMonitor.Services;
using System;

namespace SolarMonitor.Views;

public partial class DashboardPage : ContentPage
{
    private readonly LocationService _locationService;
    private readonly WeatherService _weatherService;

    public DashboardPage()
    {
        InitializeComponent();
        _locationService = new LocationService();
        _weatherService = new WeatherService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDataAsync();
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        LocationLabel.Text = "Obteniendo ubicación...";
        
        var location = await _locationService.GetCurrentLocationAsync();
        if (location == null)
        {
            LocationLabel.Text = "No se pudo obtener la ubicación";
            return;
        }

        var city = await _locationService.GetCityNameAsync(location);
        LocationLabel.Text = city;

        // Fetch Weather and UV
        var weather = await _weatherService.GetWeatherAsync(location.Latitude, location.Longitude);
        var uv = await _weatherService.GetUvIndexAsync(location.Latitude, location.Longitude);

        if (weather != null && weather.Current != null)
        {
            WeatherTempLabel.Text = $"{weather.Current.Temperature} °C";
            WeatherDescLabel.Text = _weatherService.GetWeatherDescription(weather.Current.WeatherCode);
        }
        else
        {
            WeatherTempLabel.Text = "N/A";
            WeatherDescLabel.Text = "Error";
        }

        if (uv != null && uv.Current != null)
        {
            double uvIndex = uv.Current.UvIndex;
            UvIndexLabel.Text = uvIndex.ToString("0.0");
            
            if (uvIndex < 3)
            {
                UvRiskLabel.Text = "Riesgo Bajo (Seguro)";
                UvFrame.BackgroundColor = Colors.LightGreen;
            }
            else if (uvIndex < 6)
            {
                UvRiskLabel.Text = "Riesgo Moderado";
                UvFrame.BackgroundColor = Colors.Yellow;
            }
            else if (uvIndex < 8)
            {
                UvRiskLabel.Text = "Riesgo Alto";
                UvFrame.BackgroundColor = Colors.Orange;
            }
            else
            {
                UvRiskLabel.Text = "Riesgo Muy Alto / Extremo";
                UvFrame.BackgroundColor = Colors.Red;
            }
        }
        else
        {
            UvIndexLabel.Text = "N/A";
            UvRiskLabel.Text = "Error al obtener UV";
            UvFrame.BackgroundColor = Colors.LightGray;
        }
    }
}
