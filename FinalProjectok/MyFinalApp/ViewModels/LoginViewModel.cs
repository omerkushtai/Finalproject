
using Models;
using Services;

namespace ViewModels;

public class LoginViewModel : BasePageViewModel
{
    private readonly IDatabaseService _databaseService;

    public LoginViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;

        Title = "Welcome back";
        Description = "Log in to continue to your playlists.";
        PrimaryButtonText = "Log in";

        PrimaryCommand = new Command(async () => await LoginAsync());

        GoToRegistrationCommand = new Command(async () =>
        {
            await Shell.Current.GoToAsync(
                nameof(Views.RegistrationPage));
        });
    }

    public System.Windows.Input.ICommand GoToRegistrationCommand { get; }

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Password))
        {
            StatusMessage = "Please enter your email and password.";
            return;
        }

        try
        {
            var result = await _databaseService.ValidateUserAsync(
                Email.Trim(), Password);

           if (!result.IsSuccess || result.AuthenticatedUser == null)
			{
    			StatusMessage = result.ErrorMessage
        		?? "Login failed.";

    			return;
			}

			AppSession.CurrentUser = result.AuthenticatedUser;
			if (Shell.Current is AppShell appShell)
    		appShell.UpdateMenuVisibility();

            StatusMessage = "Login successful!";

            await Shell.Current.GoToAsync("//home");
        }
        catch (Exception ex)
        {
            StatusMessage = "Login failed: " + ex.Message;
        }
    }
}
