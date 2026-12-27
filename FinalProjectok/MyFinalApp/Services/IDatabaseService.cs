using Models;

namespace Services;

public interface IDatabaseService
{
    // Initialization
    Task InitializeAsync();
    Task SeedInitialDataAsync();

    // Users
    Task RegisterUserAsync(User user);
    Task<AuthResult> ValidateUserAsync(string usernameOrEmail, string password);
    Task<bool> DoesUserExistAsync(string username, string email);
    Task<User?> GetUserAsync(int userId);
    Task<List<User>> GetAllUsersAsync();
    Task<int> SaveUserAsync(User user);
    Task<int> DeleteUserAsync(User user);

    // Admin user management
    Task<int> SetUserBlockedAsync(int userId, bool isBlocked);
    Task<int> ChangeUserRoleAsync(int userId, string newRole);

    // Playlists
    Task<List<Playlist>> GetPlaylistsAsync(int userId);
    Task<Playlist?> GetPlaylistAsync(int playlistId);
    Task<int> SavePlaylistAsync(Playlist playlist);
    Task<int> DeletePlaylistAsync(Playlist playlist);

    // Tracks
    Task<List<Track>> GetTracksAsync(int playlistId);
    Task<int> SaveTrackAsync(Track track);
    Task<int> DeleteTrackAsync(Track track);

    // Statistics
    Task<PlaylistStats> GetPlaylistStatsAsync(int playlistId);
}