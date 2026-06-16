using Microsoft.Maui.Controls;
using System;

namespace SolarMonitor.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        // Navigate back to Login Page
        await Shell.Current.GoToAsync("//LoginPage");
    }
}
