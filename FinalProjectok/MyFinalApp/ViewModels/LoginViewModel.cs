using Microsoft.Maui.Controls;

namespace ViewModels;

public class LoginViewModel : BasePageViewModel
{
    public LoginViewModel()
    {
        Title = "Welcome back";
        Description = "Log in to continue to your playlists.";
        PrimaryButtonText = "Log in";
        PrimaryCommand = new Command(() =>
        {
            StatusMessage = "Login screen (demo). Connect an authentication service to verify users.";
        });
    }
}