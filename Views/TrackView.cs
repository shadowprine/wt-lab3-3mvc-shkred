using WtLab3Music.Models;

namespace WtLab3Music.Views;

public class TrackView
{
    public void ShowMenu()
    {
        Console.WriteLine("=== МУЗЫКАЛЬНАЯ МЕДИАТЕКА. MVC ===");
        Console.WriteLine("1. Показать треки");
        Console.WriteLine("2. Найти трек по ID");
        Console.WriteLine("3. Добавить трек");
        Console.WriteLine("4. Удалить трек");
        Console.WriteLine("5. Поиск по названию");
        Console.WriteLine("0. Выход");
    }

    public string? Read(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public void ShowTracks(IEnumerable<Track> tracks)
    {
        Console.WriteLine("=== СПИСОК ТРЕКОВ ===");
        bool any = false;
        foreach (Track track in tracks)
        {
            any = true;
            Console.WriteLine($"{track.Id}. {track.Title} | {track.ArtistName} | " +
                $"{track.Genre} | {track.DurationSeconds} сек. | " +
                (track.IsAvailable ? "доступен" : "недоступен"));
        }
        if (!any) ShowMessage("Треки не найдены.");
    }

    public void ShowTrack(Track track)
    {
        Console.WriteLine("=== МУЗЫКАЛЬНЫЙ ТРЕК ===");
        Console.WriteLine($"ID: {track.Id}");
        Console.WriteLine($"Название: {track.Title}");
        Console.WriteLine($"Исполнитель: {track.ArtistName}");
        Console.WriteLine($"Альбом: {track.AlbumTitle}");
        Console.WriteLine($"Жанр: {track.Genre}");
        Console.WriteLine($"Длительность: {track.DurationSeconds} сек.");
        Console.WriteLine($"Тип: {track.TrackType}");
        Console.WriteLine($"Доступен: {(track.IsAvailable ? "Да" : "Нет")}");
    }

    public void ShowMessage(string message) => Console.WriteLine(message);
}
