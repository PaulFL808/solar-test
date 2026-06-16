using Microsoft.Maui.Devices.Sensors;
using System.Threading.Tasks;

namespace SolarMonitor.Services;

public class LocationService
{
    public async Task<Location> GetCurrentLocationAsync()
    {
        try
        {
            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var location = await Geolocation.Default.GetLocationAsync(request);

            if (location != null)
                return location;
        }
        catch (Exception ex)
        {
            // Manejar errores (ej. permisos denegados, sin GPS, etc)
            System.Diagnostics.Debug.WriteLine($"Error obteniendo ubicación: {ex.Message}");
        }

        return null;
    }

    public async Task<string> GetCityNameAsync(Location location)
    {
        try
        {
            var placemarks = await Geocoding.Default.GetPlacemarksAsync(location.Latitude, location.Longitude);
            var placemark = placemarks?.FirstOrDefault();

            if (placemark != null)
            {
                return placemark.Locality ?? placemark.AdminArea ?? "Ubicación desconocida";
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error obteniendo ciudad: {ex.Message}");
        }

        return "Ubicación desconocida";
    }
}
