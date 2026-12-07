using Microsoft.Maui.Controls;

namespace ViewModels;

public class ContactViewModel : BasePageViewModel
{
    public ContactViewModel()
    {
        Title = "Contact us";
        Description = "Have a question or suggestion? Send the PlaylistSwap team a message.";
        PrimaryButtonText = "Send message";
        PrimaryCommand = new Command(() =>
        {
            StatusMessage = "Your message was recorded for this demo. Add an email/API service to send it.";
        });
    }
}