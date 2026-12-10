using SQLite;
namespace Models;
[Table("Tracks")]
public class Track
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // Foreign key to Playlists.Id
    [Indexed, NotNull]
    public int PlaylistId { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    public string Artist { get; set; } = string.Empty;
    public string Album { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }

    // Spotify or Apple Music
    public string MusicPlatform { get; set; } = string.Empty;

    public string ExternalTrackId { get; set; } = string.Empty;

    [Ignore]
    public string FormattedDuration =>
        DurationSeconds > 0
            ? $"{DurationSeconds / 60}:{DurationSeconds % 60:D2}"
            : "Unknown";
}