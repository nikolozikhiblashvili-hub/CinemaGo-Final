using System.Security.Cryptography;
using System.Text;

namespace CinemaGo.Application;

public partial class CinemaSystem
{
    private static readonly TimeSpan CleaningBreak = TimeSpan.FromMinutes(15);

    private static readonly Dictionary<string, decimal> PromoCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["STUDENT"] = 20m,
        ["CINEMA10"] = 10m,
        ["SUMMER25"] = 25m
    };

    private readonly IFileManager _files;
    private readonly IEmailService _email;
    private readonly ILogger _log;

    private readonly List<User> _users;
    private readonly List<Movie> _movies;
    private readonly List<Hall> _halls;
    private readonly List<Session> _sessions;
    private readonly List<Booking> _bookings;

    public CinemaSystem(IFileManager files, IEmailService email, ILogger log)
    {
        _files = files;
        _email = email;
        _log = log;

        _users = files.LoadUsers();
        _movies = files.LoadMovies();
        _halls = files.LoadHalls();
        _sessions = files.LoadSessions(_movies, _halls);
        _bookings = files.LoadBookings(_users, _sessions);

        RestoreSeats();
    }

    private void RestoreSeats()
    {
        foreach (var booking in _bookings.Where(b => b.IsActive))
        {
            var seat = booking.Session.GetSeat(booking.Row, booking.SeatNumber);
            if (seat == null) _log.Warning($"Booking {booking.BookingId} points to a non-existing seat.");
            else if (!seat.IsFree) _log.Warning($"Booking {booking.BookingId}: seat is double-booked in the file.");
            else seat.Book();
        }
    }

    private static string NextId(string prefix, IEnumerable<string> existingIds, int firstNumber, int minDigits = 1)
    {
        int max = existingIds
            .Select(id => new string(id.Reverse().TakeWhile(char.IsDigit).Reverse().ToArray()))
            .Where(digits => digits.Length > 0)
            .Select(int.Parse)
            .DefaultIfEmpty(firstNumber - 1)
            .Max();
        return prefix + Math.Max(max + 1, firstNumber).ToString().PadLeft(minDigits, '0');
    }

    private static string NewTicketCode(ISet<string> usedCodes)
    {
        const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        string code;
        do
        {
            var chars = new char[6];
            for (int i = 0; i < chars.Length; i++) chars[i] = alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];
            code = "CG-" + new string(chars);
        } while (usedCodes.Contains(code));
        return code;
    }
}
