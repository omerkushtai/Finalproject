using Microsoft.Maui.Controls;
using System.Windows.Input;

namespace ViewModels;

public class LoginViewModel : BasePageViewModel
{
    public ICommand GoToRegistrationCommand { get; }

    public LoginViewModel()
    {
        Title = "Welcome back";
        Description = "Log in to continue to your playlists.";
        PrimaryButtonText = "Log in";

        PrimaryCommand = new Command(async () =>
        {
            await Shell.Current.GoToAsync("//home");
        });

        GoToRegistrationCommand = new Command(async () =>
        {
            await Shell.Current.GoToAsync(
                nameof(Views.RegistrationPage));
        });
    }
}