using Microsoft.Maui.Controls;
using SolarMonitor.Views;

namespace SolarMonitor;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(DashboardPage), typeof(DashboardPage));
        Routing.RegisterRoute(nameof(TipsPage), typeof(TipsPage));
        Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
        Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
    }
}
