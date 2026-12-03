using System.Security.Cryptography;
using System.Text;

namespace CinemaGo.Application;

public partial class CinemaSystem
{
    public List<(string Title, int Bookings)> GetPopularity() =>
        _bookings
            .Where(b => b.IsActive)
            .GroupBy(b => b.Session.Movie.Title)
            .Select(g => (Title: g.Key, Bookings: g.Count()))
            .OrderByDescending(x => x.Bookings)
            .ThenBy(x => x.Title)
            .ToList();

    public int TotalFreeSeats() =>
        _sessions.Where(s => s.IsActive && s.StartTime > DateTime.Now).Sum(s => s.FreeSeatsCount);
}
