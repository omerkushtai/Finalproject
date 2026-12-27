using Models;
using Views;

namespace MyFinalApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(RegistrationPage),
            typeof(RegistrationPage));
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        AppSession.Logout();

        await Shell.Current.GoToAsync("//LoginPage");
    }
}