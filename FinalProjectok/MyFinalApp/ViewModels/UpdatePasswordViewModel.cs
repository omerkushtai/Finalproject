using Microsoft.Maui.Controls;

namespace ViewModels;

public class UpdatePasswordViewModel : BasePageViewModel
{
    public UpdatePasswordViewModel()
    {
        Title = "Update password";
        Description = "Choose a new password for your account.";
        PrimaryButtonText = "Update password";
        PrimaryCommand = new Command(() =>
        {
            StatusMessage = "Password update screen (demo). Connect it to your authentication system.";
        });
    }
}