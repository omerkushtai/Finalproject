namespace MyFinalApp;

using Views;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(RegistrationPage),
            typeof(RegistrationPage));
    }
}