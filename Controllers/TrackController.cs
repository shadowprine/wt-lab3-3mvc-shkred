using WtLab3Music.Models;
using WtLab3Music.Views;

namespace WtLab3Music.Controllers;

public class TrackController
{
    private readonly List<Track> _tracks;
    private readonly TrackView _view;
    private int _nextId;

    public TrackController(List<Track> tracks, TrackView view)
    {
        _tracks = tracks;
        _view = view;
        _nextId = tracks.Select(t => t.Id).DefaultIfEmpty(0).Max() + 1;
    }

    public void Index() => _view.ShowTracks(_tracks);

    public void Show(int id)
    {
        Track? track = _tracks.FirstOrDefault(t => t.Id == id);
        if (track is null) _view.ShowMessage("Трек не найден.");
        else _view.ShowTrack(track);
    }

    public void Add(Track track)
    {
        if (string.IsNullOrWhiteSpace(track.Title) ||
            string.IsNullOrWhiteSpace(track.ArtistName) ||
            string.IsNullOrWhiteSpace(track.AlbumTitle) ||
            string.IsNullOrWhiteSpace(track.Genre) ||
            track.DurationSeconds is < 1 or > 3600)
        {
            _view.ShowMessage("Некорректные данные трека.");
            return;
        }
        track.Id = _nextId++;
        _tracks.Add(track);
        _view.ShowMessage($"Трек успешно добавлен. ID: {track.Id}");
    }

    public void Delete(int id)
    {
        Track? track = _tracks.FirstOrDefault(t => t.Id == id);
        if (track is null)
        {
            _view.ShowMessage("Трек не найден.");
            return;
        }
        _tracks.Remove(track);
        _view.ShowMessage("Трек успешно удалён.");
    }

    public void Search(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            _view.ShowMessage("Введите непустую строку поиска.");
            return;
        }
        var result = _tracks.Where(t => t.Title.Contains(
            text.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        _view.ShowTracks(result);
    }

    public void Run()
    {
        _view.ShowMenu();
        while (true)
        {
            string? command = _view.Read("\nВыберите действие: ");
            switch (command?.Trim())
            {
                case "1": Index(); break;
                case "2": WithId(Show); break;
                case "3": AddByUserInput(); break;
                case "4": WithId(Delete); break;
                case "5": Search(_view.Read("Название или его часть: ") ?? ""); break;
                case "0":
                case null: return;
                default: _view.ShowMessage("Неизвестная команда."); break;
            }
        }
    }

    private void WithId(Action<int> action)
    {
        if (int.TryParse(_view.Read("Введите ID трека: "), out int id) && id > 0)
            action(id);
        else
            _view.ShowMessage("Некорректный ID.");
    }

    private void AddByUserInput()
    {
        string? title = _view.Read("Название: ");
        string? artist = _view.Read("Исполнитель: ");
        string? album = _view.Read("Альбом: ");
        string? genre = _view.Read("Жанр: ");
        string? duration = _view.Read("Длительность в секундах (1–3600): ");
        string? availability = _view.Read("Доступен (1 — да, 0 — нет): ");
        if (title is null || artist is null || album is null || genre is null ||
            !int.TryParse(duration, out int seconds) || seconds is < 1 or > 3600 ||
            availability is not ("1" or "0"))
        {
            _view.ShowMessage("Некорректные данные трека.");
            return;
        }
        Add(new Track
        {
            Title = title.Trim(), ArtistName = artist.Trim(),
            AlbumTitle = album.Trim(), Genre = genre.Trim(),
            DurationSeconds = seconds, IsAvailable = availability == "1"
        });
    }
}
