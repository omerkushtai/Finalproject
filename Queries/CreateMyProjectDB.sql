
-- PlaylistSwap database schema

PRAGMA foreign_keys = ON;

-- Users table
CREATE TABLE IF NOT EXISTS Users (
                                     Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                     Username TEXT NOT NULL UNIQUE,
                                     Email TEXT NOT NULL UNIQUE,
                                     Password TEXT NOT NULL,
                                     FirstName TEXT,
                                     LastName TEXT,
                                     Phone TEXT,
                                     Role TEXT NOT NULL DEFAULT 'Guest'
                                     CHECK (Role IN ('Guest', 'Registered', 'Admin'))
    );

-- Playlists table
CREATE TABLE IF NOT EXISTS Playlists (
                                         Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                         UserId INTEGER NOT NULL,
                                         Name TEXT NOT NULL,
                                         MusicPlatform TEXT NOT NULL
                                         CHECK (MusicPlatform IN ('Spotify', 'Apple Music')),
    Description TEXT,
    CreatedAt TEXT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
    );

-- Tracks table
CREATE TABLE IF NOT EXISTS Tracks (
                                      Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                      PlaylistId INTEGER NOT NULL,
                                      Title TEXT NOT NULL,
                                      Artist TEXT,
                                      Album TEXT,
                                      DurationSeconds INTEGER NOT NULL DEFAULT 0,
                                      MusicPlatform TEXT,
                                      ExternalTrackId TEXT,
                                      FOREIGN KEY (PlaylistId) REFERENCES Playlists(Id) ON DELETE CASCADE
    );

-- Indexes
CREATE INDEX IF NOT EXISTS IX_Playlists_UserId
    ON Playlists(UserId);

CREATE INDEX IF NOT EXISTS IX_Tracks_PlaylistId
    ON Tracks(PlaylistId);

CREATE INDEX IF NOT EXISTS IX_Tracks_Title
    ON Tracks(Title);
