using Microsoft.Maui.Controls;

namespace ViewModels;

public class HowItWorksViewModel: BasePageViewModel
{
    public HowItWorksViewModel()
    {
        Title = "How PlaylistSwap works";
        Description = "1. Connect your Spotify and/or Apple Music account.\n\n2. Choose a playlist and select the destination service.\n\n3. Review the songs and start the transfer.\n\n4. Explore AI-based recommendations and your listening statistics.";
        PrimaryButtonText = "Start exploring";
        PrimaryCommand = new Command(() =>
        {
            StatusMessage = "You can start by connecting your music accounts.";
        });
    }
}