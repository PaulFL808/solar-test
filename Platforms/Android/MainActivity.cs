using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;

namespace SolarMonitor;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        ScheduleDailyWeatherNotification();
    }

    private void ScheduleDailyWeatherNotification()
    {
        var alarmManager = (AlarmManager)GetSystemService(Context.AlarmService);
        var intent = new Intent(this, typeof(Platforms.Android.WeatherReceiver));
        var pendingIntent = PendingIntent.GetBroadcast(this, 0, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

        var now = Java.Util.Calendar.Instance;
        var next6am = (Java.Util.Calendar)now.Clone();
        next6am.Set(Java.Util.CalendarField.HourOfDay, 6);
        next6am.Set(Java.Util.CalendarField.Minute, 0);
        next6am.Set(Java.Util.CalendarField.Second, 0);

        if (now.TimeInMillis > next6am.TimeInMillis)
        {
            next6am.Add(Java.Util.CalendarField.DayOfMonth, 1);
        }

        alarmManager.SetInexactRepeating(AlarmType.RtcWakeup, next6am.TimeInMillis, AlarmManager.IntervalDay, pendingIntent);
    }
}
