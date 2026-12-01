namespace ViewModels;

public class MyPlaylistsViewModel
{
    public string Title => "My Playlists";

    public List<string> Playlists { get; } = new()
    {
        "My Favorites",
        "Female Rage",
        "Chill Vibes",
        "Road Trip",
        "Pop Hits"
    };
}