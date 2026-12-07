using Microsoft.Maui.Controls;

namespace ViewModels;

public class LogoutViewModel : BasePageViewModel
{
    public LogoutViewModel()
    {
        Title = "Log out";
        Description = "You are about to leave your PlaylistSwap account.";
        PrimaryButtonText = "Return to login";
        PrimaryCommand = new Command(() =>
        {
            StatusMessage = "You have been logged out (demo).";
        });
    }
}