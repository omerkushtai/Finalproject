using Microsoft.Maui.Controls;

namespace ViewModels;

public class FAQViewModel : BasePageViewModel
{
    public FAQViewModel()
    {
        Title = "Frequently Asked Questions";

        Description =
            "Find answers to common questions about PlaylistSwap.";

        PrimaryButtonText = "Got it";

        PrimaryCommand = new Command(() =>
        {
            StatusMessage = "Thank you for using PlaylistSwap!";
        });
    }
}