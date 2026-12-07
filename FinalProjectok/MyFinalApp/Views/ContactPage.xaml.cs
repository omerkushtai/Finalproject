using ViewModels;

namespace Views;

public partial class ContactPage : ContentPage
{
    public ContactPage()
    {
        InitializeComponent();
        BindingContext = new ContactViewModel();
    }
}