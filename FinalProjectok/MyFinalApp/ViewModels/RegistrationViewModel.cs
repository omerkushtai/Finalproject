using Microsoft.Maui.Controls;

namespace ViewModels;

public class RegistrationViewModel : BasePageViewModel
{
    public RegistrationViewModel()
    {
        Title = "Create an account";
        Description = "Join PlaylistSwap and keep all your playlists in one place.";
        PrimaryButtonText = "Create account";
        PrimaryCommand = new Command(() =>
        {
            StatusMessage = "Registration screen (demo). Account creation requires a backend/database.";
        });
    }
}