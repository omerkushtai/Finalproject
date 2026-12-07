using Microsoft.Maui.Controls;

namespace ViewModels;

public class AdminViewModel : BasePageViewModel
{
    public AdminViewModel()
    {
        Title = "Admin dashboard";
        Description = "Manage PlaylistSwap users and review app activity.";
        PrimaryButtonText = "Refresh dashboard";
        PrimaryCommand = new Command(() =>
        {
            StatusMessage = "Admin dashboard (static example). Add real admin permissions and database data.";
        });
    }
}