namespace WtLab3Music.Models;

public class Track
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string ArtistName { get; set; } = "";
    public string AlbumTitle { get; set; } = "";
    public string Genre { get; set; } = "";
    public int DurationSeconds { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string TrackType { get; set; } = "Обычный трек";
}
