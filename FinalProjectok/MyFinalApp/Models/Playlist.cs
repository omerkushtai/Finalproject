using SQLite;
namespace Models;

[Table("Playlists")]
public class Playlist
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public int UserId { get; set; }

    [NotNull]
    public string Name { get; set; } = string.Empty;

    // Spotify or Apple Music
    [NotNull]
    public string MusicPlatform { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Ignore]
    public int TrackCount { get; set; }
}