using Android.App;
using Android.Content;
using AndroidX.Core.App;
using SolarMonitor.Services;
using System.Threading.Tasks;

namespace SolarMonitor.Platforms.Android;

[BroadcastReceiver(Enabled = true, Exported = true)]
public class WeatherReceiver : BroadcastReceiver
{
    public override void OnReceive(Context context, Intent intent)
    {
        Task.Run(async () => {
            var locService = new LocationService();
            var weatherService = new WeatherService();
            var location = await locService.GetCurrentLocationAsync();
            if (location != null && context != null)
            {
                var weather = await weatherService.GetWeatherAsync(location.Latitude, location.Longitude);
                if (weather != null && weather.Current != null)
                {
                    string msg = "Buen clima para hoy.";
                    if (weather.Current.WeatherCode >= 61 && weather.Current.WeatherCode <= 65)
                        msg = "Parece que lloverá, ¡no olvides tu paraguas!";
                    else if (weather.Current.Temperature > 25)
                        msg = "Hace calor, ¡usa bloqueador solar!";

                    var channelId = "weather_channel";
                    var notificationManager = (NotificationManager)context.GetSystemService(Context.NotificationService);

                    if (global::Android.OS.Build.VERSION.SdkInt >= global::Android.OS.BuildVersionCodes.O)
                    {
                        var channel = new NotificationChannel(channelId, "Reporte Solar", NotificationImportance.Low);
                        notificationManager?.CreateNotificationChannel(channel);
                    }

                    var builder = new NotificationCompat.Builder(context, channelId)
                        .SetSmallIcon(global::Android.Resource.Drawable.IcMenuInfoDetails)
                        .SetContentTitle("Reporte Solar")
                        .SetContentText(msg)
                        .SetPriority(NotificationCompat.PriorityLow);

                    notificationManager?.Notify(100, builder.Build());
                }
            }
        });
    }
}
