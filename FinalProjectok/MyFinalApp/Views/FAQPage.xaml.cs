using ViewModels;

namespace Views;

public partial class FAQPage : ContentPage
{
    public FAQPage()
    {
        InitializeComponent();
        BindingContext = new FAQViewModel();
    }
}