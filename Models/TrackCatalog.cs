namespace WtLab3Music.Models;

public static class TrackCatalog
{
    public static List<Track> Create() => new()
    {
        new Track
        {
            Id = 1, Title = "City Lights", ArtistName = "Neon Horizon",
            AlbumTitle = "City Lights", Genre = "Electronic",
            DurationSeconds = 214, IsAvailable = true,
            TrackType = "Обычный трек"
        },
        new Track
        {
            Id = 2, Title = "Blue Waves", ArtistName = "Luna Vale",
            AlbumTitle = "Blue Waves", Genre = "Pop",
            DurationSeconds = 203, IsAvailable = true,
            TrackType = "Студийная запись"
        },
        new Track
        {
            Id = 3, Title = "Night Drive Live", ArtistName = "Neon Horizon",
            AlbumTitle = "City Lights", Genre = "Electronic",
            DurationSeconds = 312, IsAvailable = true,
            TrackType = "Концертная запись"
        },
        new Track
        {
            Id = 4, Title = "Blue Waves Remix", ArtistName = "Luna Vale",
            AlbumTitle = "Blue Waves", Genre = "Pop",
            DurationSeconds = 226, IsAvailable = true,
            TrackType = "Ремикс"
        },
        new Track
        {
            Id = 5, Title = "First Light", ArtistName = "The Echoes",
            AlbumTitle = "First Light", Genre = "Rock",
            DurationSeconds = 185, IsAvailable = true,
            TrackType = "Обычный трек"
        },
        new Track
        {
            Id = 6, Title = "Golden Hour", ArtistName = "Luna Vale",
            AlbumTitle = "Blue Waves", Genre = "Pop",
            DurationSeconds = 198, IsAvailable = true,
            TrackType = "Студийная запись"
        },
        new Track
        {
            Id = 7, Title = "Northern Sky", ArtistName = "The Echoes",
            AlbumTitle = "First Light", Genre = "Rock",
            DurationSeconds = 275, IsAvailable = false,
            TrackType = "Концертная запись"
        },
    };
}
