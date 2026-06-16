using Microsoft.Maui.Controls;
using System;

namespace SolarMonitor.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string user = UsernameEntry.Text;
        string pass = PasswordEntry.Text;

        if (user == "admin" && pass == "admin123")
        {
            ErrorLabel.IsVisible = false;
            // Navigate to main shell structure
            await Shell.Current.GoToAsync("//DashboardPage");
        }
        else
        {
            ErrorLabel.Text = "Credenciales incorrectas";
            ErrorLabel.IsVisible = true;
        }
    }
}
