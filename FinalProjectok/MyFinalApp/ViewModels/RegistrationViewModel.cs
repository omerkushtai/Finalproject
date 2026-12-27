using Models;
using Services;

namespace ViewModels;

public class RegistrationViewModel : BasePageViewModel
{
    private readonly IDatabaseService _databaseService;

    public RegistrationViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;

        Title = "Create Account";
        Description = "Sign up to start using PlaylistSwap.";
        PrimaryButtonText = "Sign Up";

        PrimaryCommand = new Command(async () => await RegisterAsync());
    }

    private async Task RegisterAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) ||
            string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Password) ||
            string.IsNullOrWhiteSpace(ConfirmPassword))
        {
            StatusMessage = "Please fill in all fields.";
            return;
        }

        if (Password != ConfirmPassword)
        {
            StatusMessage = "Passwords do not match.";
            return;
        }

        try
        {
            string email = Email.Trim();

            bool exists = await _databaseService.DoesUserExistAsync(
                email, email);

            if (exists)
            {
                StatusMessage = "An account with this email already exists.";
                return;
            }

            string[] nameParts = Name.Trim().Split(' ', 2);

            var user = new User
            {
                Username = email,
                Email = email,
                Password = Password,
                FirstName = nameParts[0],
                LastName = nameParts.Length > 1 ? nameParts[1] : "",
                Role = "User",
                IsBlocked = false
            };

            await _databaseService.RegisterUserAsync(user);

            await Shell.Current.DisplayAlert(
                "Success",
                "Your account has been created! Please log in.",
                "Continue");

            await Shell.Current.GoToAsync("//LoginPage");
        }
        catch (Exception ex)
        {
            StatusMessage = "Registration failed: " + ex.Message;
        }
    }
}
