namespace ViewModels;

public class AIRecommendationsViewModel
{
    public string Title => "AI Recommendations";
    public string Description => "Discover new music based on your listening preferences.";

    public List<string> Recommendations { get; } = new()
    {
        "Song 1 - Recommended for you",
        "Song 2 - Similar to your favorites",
        "Song 3 - You might enjoy this",
        "Song 4 - Based on your playlists"
    };
}