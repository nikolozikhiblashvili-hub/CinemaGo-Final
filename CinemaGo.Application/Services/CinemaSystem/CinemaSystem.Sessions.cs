using System.Security.Cryptography;
using System.Text;

namespace CinemaGo.Application;

public partial class CinemaSystem
{
    public List<Hall> GetHalls() => _halls.ToList();

    public Session GetSession(string id) =>
        _sessions.FirstOrDefault(s => s.SessionId.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase))
        ?? throw new CinemaException($"Session '{id}' was not found.");

    public List<Session> FindSessions(string? genre = null, string? title = null, DateTime? date = null, bool onlyUpcoming = true)
    {
        return _sessions
            .Where(s => !onlyUpcoming || (s.IsActive && s.StartTime > DateTime.Now))
            .Where(s => string.IsNullOrWhiteSpace(genre) || s.Movie.Genre.Contains(genre.Trim(), StringComparison.OrdinalIgnoreCase))
            .Where(s => string.IsNullOrWhiteSpace(title) || s.Movie.Title.Contains(title.Trim(), StringComparison.OrdinalIgnoreCase))
            .Where(s => date == null || s.StartTime.Date == date.Value.Date)
            .OrderBy(s => s.StartTime)
            .ToList();
    }

    public Session CreateSession(string movieId, string hallId, DateTime start, decimal standardPrice, decimal vipPrice)
    {
        var movie = GetMovie(movieId);
        var hall = _halls.FirstOrDefault(h => h.HallId.Equals(hallId.Trim(), StringComparison.OrdinalIgnoreCase))
                   ?? throw new CinemaException($"Hall '{hallId}' was not found.");

        if (start <= DateTime.Now) throw new CinemaException("A session cannot be scheduled in the past.");
        if (standardPrice <= 0 || vipPrice <= 0) throw new CinemaException("Prices must be greater than zero.");

        var newEnd = start.AddMinutes(movie.DurationMinutes) + CleaningBreak;
        var clash = _sessions
            .Where(s => s.IsActive && s.Hall == hall)
            .FirstOrDefault(s => start < s.StartTime.AddMinutes(s.Movie.DurationMinutes) + CleaningBreak && s.StartTime < newEnd);
        if (clash != null)
            throw new CinemaException($"The hall is busy: overlaps with session {clash.SessionId} ({clash.StartTime:yyyy-MM-dd HH:mm}).");

        var session = new Session(NextId("S", _sessions.Select(s => s.SessionId), 101), movie, hall, start, standardPrice, vipPrice);
        _sessions.Add(session);
        _files.SaveSessions(_sessions);
        _log.Info($"Session created: {session.SessionId} movie={movie.MovieId} hall={hall.HallId} start={start:yyyy-MM-dd HH:mm}.");
        return session;
    }

    public int CancelSession(string sessionId)
    {
        var session = GetSession(sessionId);
        if (!session.IsActive) throw new CinemaException("The session is already cancelled.");

        session.Cancel();
        var affected = _bookings.Where(b => b.Session == session && b.IsActive).ToList();
        foreach (var booking in affected)
        {
            booking.Cancel();
            session.GetSeat(booking.Row, booking.SeatNumber)?.Cancel();
            var (subject, body) = EmailTemplates.SessionCancelled(booking);
            _email.Send(booking.User.Email, subject, body);
        }

        _files.SaveBookings(_bookings);
        _files.SaveSessions(_sessions);
        _log.Info($"Session cancelled: {session.SessionId}. Bookings cancelled automatically: {affected.Count}.");
        return affected.Count;
    }
}
