using Microsoft.Maui.Controls;

namespace ViewModels;

public class UpdateUserDetailViewModel : BasePageViewModel
{
    public UpdateUserDetailViewModel()
    {
        Title = "Update your details";
        Description = "Edit the personal information associated with your account.";
        PrimaryButtonText = "Save changes";
        PrimaryCommand = new Command(() =>
        {
            StatusMessage = "Your details were saved (demo only).";
        });
    }
}