
using SQLite;
using Models;

namespace Services;

public class SQLiteDatabaseService : IDatabaseService
{
    private readonly SQLiteAsyncConnection _database;

    public SQLiteDatabaseService()
    {
        _database = new SQLiteAsyncConnection(
            Constants.DatabasePath,
            Constants.Flags
        );
    }

    // Initialize the database and create tables
    public async Task InitializeAsync()
    {
        await _database.CreateTableAsync<User>();
        await _database.CreateTableAsync<Playlist>();
        await _database.CreateTableAsync<Track>();

        await SeedInitialDataAsync();
    }

    // Add initial Admin and sample data if the database is empty
    public async Task SeedInitialDataAsync()
    {
        var users = await _database.Table<User>().ToListAsync();

        if (users.Count > 0)
            return;

        var admin = new User
        {
            Username = "admin",
            Email = "admin@playlistswap.com",
            Password = "Admin123!",
            FirstName = "Admin",
            LastName = "User",
            Role = "Admin"
        };

        await _database.InsertAsync(admin);

        var playlist = new Playlist
        {
            UserId = admin.Id,
            Name = "My First Playlist",
            MusicPlatform = "Spotify",
            Description = "Sample playlist"
        };

        await _database.InsertAsync(playlist);

        var track = new Track
        {
            PlaylistId = playlist.Id,
            Title = "Sample Song",
            Artist = "Sample Artist",
            Album = "Sample Album",
            DurationSeconds = 210,
            MusicPlatform = "Spotify",
            ExternalTrackId = "sample001"
        };

        await _database.InsertAsync(track);
    }

    // Register a new user
  
	public async Task RegisterUserAsync(User user)
	{
    	user.Role = "User";
    	user.IsBlocked = false;

    	await _database.InsertAsync(user);
	}

    // Validate login details
   
	public async Task<AuthResult> ValidateUserAsync(
   		string usernameOrEmail,
    	string password)
	{
    	var users = await _database.QueryAsync<User>(
        	"SELECT * FROM Users WHERE Username = ? COLLATE NOCASE OR Email = ? COLLATE NOCASE",
        	usernameOrEmail,
        	usernameOrEmail
   	 );

    	var user = users.FirstOrDefault(
       	u => u.Password == password
   	 );

    	if (user == null)
    	{
       	return new AuthResult
        	{
            IsSuccess = false,
            ErrorMessage = "Incorrect username/email or password."
       		 };
   		}

    	if (user.IsBlocked)
    	{
        	return new AuthResult
        	{
            	IsSuccess = false,
            	ErrorMessage = "This account has been blocked."
        	};
    	}

    	return new AuthResult
    	{
        	IsSuccess = true,
        	AuthenticatedUser = user
    	};
	}

    // Check whether a username or email already exists
    public async Task<bool> DoesUserExistAsync(
        string username,
        string email)
    {
        var users = await _database.Table<User>().ToListAsync();

        return users.Any(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) ||
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
        );
    }

    // Get one user by ID
    public async Task<User?> GetUserAsync(int userId)
    {
        return await _database.FindAsync<User>(userId);
    }

    // Get all users
    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _database.Table<User>().ToListAsync();
    }

    // Save or update a user
    public async Task<int> SaveUserAsync(User user)
    {
        if (user.Id != 0)
            return await _database.UpdateAsync(user);

        return await _database.InsertAsync(user);
    }

    // Delete a user
    public async Task<int> DeleteUserAsync(User user)
    {
        return await _database.DeleteAsync(user);
    }

    // Get all playlists belonging to a user
    public async Task<List<Playlist>> GetPlaylistsAsync(int userId)
    {
        var playlists = await _database.Table<Playlist>()
            .Where(p => p.UserId == userId)
            .ToListAsync();

        foreach (var playlist in playlists)
        {
            var tracks = await _database.Table<Track>()
                .Where(t => t.PlaylistId == playlist.Id)
                .ToListAsync();

            playlist.TrackCount = tracks.Count;
        }

        return playlists;
    }

    // Get one playlist
    public async Task<Playlist?> GetPlaylistAsync(int playlistId)
    {
        return await _database.FindAsync<Playlist>(playlistId);
    }

    // Save or update a playlist
    public async Task<int> SavePlaylistAsync(Playlist playlist)
    {
        if (playlist.Id != 0)
            return await _database.UpdateAsync(playlist);

        return await _database.InsertAsync(playlist);
    }

    // Delete a playlist and its tracks
    public async Task<int> DeletePlaylistAsync(Playlist playlist)
    {
        var tracks = await GetTracksAsync(playlist.Id);

        foreach (var track in tracks)
            await _database.DeleteAsync(track);

        return await _database.DeleteAsync(playlist);
    }

    // Get all tracks in a playlist
    public async Task<List<Track>> GetTracksAsync(int playlistId)
    {
        return await _database.Table<Track>()
            .Where(t => t.PlaylistId == playlistId)
            .ToListAsync();
    }

    // Save or update a track
    public async Task<int> SaveTrackAsync(Track track)
    {
        if (track.Id != 0)
            return await _database.UpdateAsync(track);

        return await _database.InsertAsync(track);
    }

    // Delete a track
    public async Task<int> DeleteTrackAsync(Track track)
    {
        return await _database.DeleteAsync(track);
    }

    // Calculate playlist statistics
    public async Task<PlaylistStats> GetPlaylistStatsAsync(int playlistId)
    {
        var playlist = await GetPlaylistAsync(playlistId);
        var tracks = await GetTracksAsync(playlistId);

        return new PlaylistStats
        {
            PlaylistId = playlistId,
            PlaylistName = playlist?.Name ?? "Unknown playlist",
            TotalTracks = tracks.Count,
            TotalDurationSeconds = tracks.Sum(t => t.DurationSeconds)
        };
    }
    // Block or unblock a user (Admin only)
    public async Task<int> SetUserBlockedAsync(
        int userId,
        bool isBlocked)
    {
        if (!AppSession.IsAdmin)
            throw new UnauthorizedAccessException(
                "Only administrators can block users.");

        var user = await _database.FindAsync<User>(userId);

        if (user == null)
            return 0;

        if (user.Id == AppSession.CurrentUser!.Id)
            throw new InvalidOperationException(
                "An administrator cannot block their own account.");

        user.IsBlocked = isBlocked;

        return await _database.UpdateAsync(user);
    }

    // Change a user's role (Admin only)
    public async Task<int> ChangeUserRoleAsync(
        int userId,
        string newRole)
    {
        if (!AppSession.IsAdmin)
            throw new UnauthorizedAccessException(
                "Only administrators can change user roles.");

        if (newRole != "User" && newRole != "Admin")
            throw new ArgumentException("Invalid role.");

        var user = await _database.FindAsync<User>(userId);

        if (user == null)
            return 0;

        if (user.Id == AppSession.CurrentUser!.Id)
            throw new InvalidOperationException(
                "An administrator cannot change their own role.");

        user.Role = newRole;

        return await _database.UpdateAsync(user);
    }

}
