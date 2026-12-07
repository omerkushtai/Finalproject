using ViewModels;

namespace Views;

public partial class UpdatePasswordPage : ContentPage
{
    public UpdatePasswordPage()
    {
        InitializeComponent();
        BindingContext = new UpdatePasswordViewModel();
    }
}