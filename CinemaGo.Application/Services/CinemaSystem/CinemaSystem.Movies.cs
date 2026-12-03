using System.Security.Cryptography;
using System.Text;

namespace CinemaGo.Application;

public partial class CinemaSystem
{
    public List<Movie> GetMovies() => _movies.ToList();

    public Movie GetMovie(string id) =>
        _movies.FirstOrDefault(m => m.MovieId.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase))
        ?? throw new CinemaException($"Movie '{id}' was not found.");

    public Movie AddMovie(string title, string genre, int durationMinutes, string ageRating)
    {
        var movie = new Movie(NextId("M", _movies.Select(m => m.MovieId), 1, 2), title, genre, durationMinutes, ageRating);
        _movies.Add(movie);
        _files.SaveMovies(_movies);
        _log.Info($"Movie added: {movie.MovieId} '{movie.Title}'.");
        return movie;
    }

    public void UpdateMovie(string id, string title, string genre, int durationMinutes, string ageRating)
    {
        var movie = GetMovie(id);
        movie.Update(title, genre, durationMinutes, ageRating);
        _files.SaveMovies(_movies);
        _log.Info($"Movie updated: {movie.MovieId} '{movie.Title}'.");
    }

    public void DeleteMovie(string id)
    {
        var movie = GetMovie(id);
        if (_sessions.Any(s => s.Movie == movie))
            throw new CinemaException("The movie has sessions and cannot be deleted. Cancel its sessions instead.");
        _movies.Remove(movie);
        _files.SaveMovies(_movies);
        _log.Info($"Movie deleted: {movie.MovieId} '{movie.Title}'.");
    }
}
