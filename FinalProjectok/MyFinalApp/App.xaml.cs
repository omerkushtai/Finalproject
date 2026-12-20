using Services;

namespace MyFinalApp;

public partial class App : Application
{
    private readonly IDatabaseService _databaseService;

    public App(IDatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var loadingPage = new ContentPage
        {
            Content = new ActivityIndicator
            {
                IsRunning = true,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            }
        };

        var window = new Window(loadingPage);

        InitializeAppAsync(window);

        return window;
    }

    private async void InitializeAppAsync(Window window)
    {
        try
        {
            await _databaseService.InitializeAsync();

            window.Page = new AppShell();
        }
        catch (Exception ex)
        {
            window.Page = new ContentPage
            {
                Content = new Label
                {
                    Text = $"Database initialization failed: {ex.Message}",
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                }
            };
        }
    }
}