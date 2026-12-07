

using ViewModels;

namespace Views;


public partial class LogoutPage : ContentPage
{
    public LogoutPage()
    {
        InitializeComponent();
        BindingContext = new LogoutViewModel();
    }
}