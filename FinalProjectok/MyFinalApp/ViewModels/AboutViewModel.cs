using Microsoft.Maui.Controls;

namespace ViewModels;

public class AboutViewModel : BasePageViewModel
{
    public AboutViewModel()
    {
        Title = "About PlaylistSwap";
        Description = "PlaylistSwap helps music fans move their playlists between Spotify and Apple Music. It also brings playlist-based recommendations and listening statistics into one place.";
        PrimaryButtonText = "Back to home";
        PrimaryCommand = new Command(() =>
        {
            StatusMessage = "PlaylistSwap: transfer playlists, discover music and view listening insights.";
        });
    }
}