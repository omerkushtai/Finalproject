using Models;
using Views;

namespace MyFinalApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(RegistrationPage),
            typeof(RegistrationPage));

        UpdateMenuVisibility();
    }

    // Update menu according to the logged-in user's role
    public void UpdateMenuVisibility()
    {
        bool isLoggedIn = AppSession.IsLoggedIn;

        HomeItem.IsVisible = true;

        ConnectItem.IsVisible = isLoggedIn;
        TransferItem.IsVisible = isLoggedIn;
        PlaylistsItem.IsVisible = isLoggedIn;
        RecommendationsItem.IsVisible = isLoggedIn;
        StatisticsItem.IsVisible = isLoggedIn;
        HistoryItem.IsVisible = isLoggedIn;
    }

    // Prevent unauthorized navigation
    protected override void OnNavigating(ShellNavigatingEventArgs args)
    {
        base.OnNavigating(args);

        string destination = args.Target.Location.OriginalString;

        bool isProtectedPage =
            destination.Contains("connect") ||
            destination.Contains("transfer") ||
            destination.Contains("playlists") ||
            destination.Contains("recommendations") ||
            destination.Contains("statistics") ||
            destination.Contains("history");

        if (isProtectedPage && !AppSession.IsLoggedIn)
        {
            args.Cancel();

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await GoToAsync("//LoginPage");
            });
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        AppSession.Logout();

        UpdateMenuVisibility();

        await GoToAsync("//LoginPage");
    }
}