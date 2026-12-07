using ViewModels;

namespace Views;

public partial class HowItWorksPage : ContentPage
{
    public HowItWorksPage()
    {
        InitializeComponent();
        BindingContext = new HowItWorksViewModel();
    }
}