using Microsoft.Maui.Controls;
using System.Windows.Input;

namespace ViewModels;

public class HomeViewModel
{
    public string Title => "Welcome to PlaylistSwap!";

    public string Description =>
        "Transfer your playlists between Spotify and Apple Music, discover new music and explore your listening statistics.";

    public ICommand ConnectCommand { get; }
    public ICommand TransferCommand { get; }
    public ICommand PlaylistsCommand { get; }
    public ICommand RecommendationsCommand { get; }
    public ICommand StatisticsCommand { get; }
    public ICommand HistoryCommand { get; }

    public HomeViewModel()
    {
        ConnectCommand = new Command(async () =>
            await Shell.Current.GoToAsync("//connect"));

        TransferCommand = new Command(async () =>
            await Shell.Current.GoToAsync("//transfer"));

        PlaylistsCommand = new Command(async () =>
            await Shell.Current.GoToAsync("//playlists"));

        RecommendationsCommand = new Command(async () =>
            await Shell.Current.GoToAsync("//recommendations"));

        StatisticsCommand = new Command(async () =>
            await Shell.Current.GoToAsync("//statistics"));

        HistoryCommand = new Command(async () =>
            await Shell.Current.GoToAsync("//history"));
    }
}
