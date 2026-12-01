namespace ViewModels;

public class TransferHistoryViewModel
{
    public string Title => "Transfer History";

    public List<string> Transfers { get; } = new()
    {
        "Spotify → Apple Music | My Favorites",
        "Apple Music → Spotify | Chill Vibes",
        "Spotify → Apple Music | Road Trip"
    };
}