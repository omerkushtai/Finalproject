namespace Models;

public class PlaylistStats
{
    public int PlaylistId { get; set; }
    public string PlaylistName { get; set; } = string.Empty;
    public int TotalTracks { get; set; }
    public int TotalDurationSeconds { get; set; }

    public double TotalDurationMinutes => TotalDurationSeconds / 60.0;

    public string FormattedTotalDuration
    {
        get
        {
            int totalMinutes = TotalDurationSeconds / 60;
            int hours = totalMinutes / 60;
            int minutes = totalMinutes % 60;
            return $"{hours}h {minutes}m";
        }
    }
}