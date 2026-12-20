using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

public class RegistrationViewModel : BasePageViewModel
{
    private readonly IDatabaseService _databaseService;

    private string _fullName = "";
    private string _email = "";
    private string _password = "";
    private string _confirmPassword = "";

    public string FullName
    {
        get => _fullName;
        set { _fullName = value; OnPropertyChanged(); }
    }

    public string Email
    {
        get => _email;
        set { _email = value; OnPropertyChanged(); }
    }

    public string Password
    {
        get => _password;
        set { _password = value; OnPropertyChanged(); }
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set { _confirmPassword = value; OnPropertyChanged(); }
    }

    public ICommand RegisterCommand { get; }

    public RegistrationViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;

        RegisterCommand = new Command(async () => await RegisterAsync());
    }

    private async Task RegisterAsync()
    {
        if (string.IsNullOrWhiteSpace(FullName) ||
            string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlert(
                "Missing information",
                "Please fill in all fields.",
                "OK");
            return;
        }

        if (Password != ConfirmPassword)
        {
            await Shell.Current.DisplayAlert(
                "Error",
                "Passwords do not match.",
                "OK");
            return;
        }

        var existingUser = await _databaseService.DoesUserExistAsync(
            Email, Email);

        if (existingUser)
        {
            await Shell.Current.DisplayAlert(
                "Error",
                "An account with this email already exists.",
                "OK");
            return;
        }

        var nameParts = FullName.Trim().Split(' ', 2);

        var user = new User
        {
            Username = Email,
            Email = Email,
            Password = Password,
            FirstName = nameParts[0],
            LastName = nameParts.Length > 1 ? nameParts[1] : "",
            Role = "Registered"
        };

        await _databaseService.RegisterUserAsync(user);

        await Shell.Current.DisplayAlert(
            "Success",
            "Your account has been created!",
            "Continue");

        await Shell.Current.GoToAsync("//home");
    }
}
