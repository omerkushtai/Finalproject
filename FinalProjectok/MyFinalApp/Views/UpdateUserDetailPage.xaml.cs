using ViewModels;

namespace Views;

public partial class UpdateUserDetailPage : ContentPage
{
    public UpdateUserDetailPage()
    {
        InitializeComponent();
        BindingContext = new UpdateUserDetailViewModel();
    }
}