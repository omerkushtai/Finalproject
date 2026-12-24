using Services;
using ViewModels;

namespace Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();

        var databaseService =
            Application.Current?.Handler?.MauiContext?.Services
                .GetService<IDatabaseService>();

        if (databaseService == null)
            throw new InvalidOperationException(
                "Database service was not found.");

        BindingContext = new LoginViewModel(databaseService);
    }
}