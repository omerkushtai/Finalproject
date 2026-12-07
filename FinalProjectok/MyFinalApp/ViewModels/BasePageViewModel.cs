
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace ViewModels;

public class BasePageViewModel : INotifyPropertyChanged
{
    private string statusMessage = "";
    private string name = "";
    private string email = "";
    private string password = "";
    private string confirmPassword = "";
    private string phone = "";
    private string message = "";
    private string currentPassword = "";
    private string newPassword = "";

    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string PrimaryButtonText { get; set; } = "Submit";

    public string StatusMessage
    {
        get => statusMessage;
        set { statusMessage = value; OnPropertyChanged(); }
    }

    public string Name
    {
        get => name;
        set { name = value; OnPropertyChanged(); }
    }

    public string Email
    {
        get => email;
        set { email = value; OnPropertyChanged(); }
    }

    public string Password
    {
        get => password;
        set { password = value; OnPropertyChanged(); }
    }

    public string ConfirmPassword
    {
        get => confirmPassword;
        set { confirmPassword = value; OnPropertyChanged(); }
    }

    public string Phone
    {
        get => phone;
        set { phone = value; OnPropertyChanged(); }
    }

    public string Message
    {
        get => message;
        set { message = value; OnPropertyChanged(); }
    }

    public string CurrentPassword
    {
        get => currentPassword;
        set { currentPassword = value; OnPropertyChanged(); }
    }

    public string NewPassword
    {
        get => newPassword;
        set { newPassword = value; OnPropertyChanged(); }
    }

    public ICommand PrimaryCommand { get; protected set; }
    public ICommand LogoutCommand { get; }

    public BasePageViewModel()
    {
        PrimaryCommand = new Command(() =>
        {
            StatusMessage = "Action completed (demo).";
        });

        LogoutCommand = new Command(async () =>
        {
            await Shell.Current.GoToAsync(nameof(Views.LoginPage));
        });
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this, new PropertyChangedEventArgs(propertyName));
    }
}
