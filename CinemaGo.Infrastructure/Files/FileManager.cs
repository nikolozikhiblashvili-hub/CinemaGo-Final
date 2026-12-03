using System.Globalization;
using System.Text;

namespace CinemaGo.Infrastructure;

public class FileManager : IFileManager
{
    private const string DateFormat = "yyyy-MM-dd HH:mm";
    private readonly string _dir;
    private readonly ILogger _log;

    public FileManager(string dataDirectory, ILogger log)
    {
        _dir = dataDirectory;
        _log = log;
        Directory.CreateDirectory(_dir);
        CreateDefaultFilesIfMissing();
    }

    public List<User> LoadUsers()
    {
        var list = new List<User>();
        ReadRecords("Users.txt", 5, c =>
        {
            int id = int.Parse(c[0], CultureInfo.InvariantCulture);
            list.Add(c[4].ToLowerInvariant() switch
            {
                "admin" => new Admin(id, c[1], c[2], c[3]),
                "customer" => new Customer(id, c[1], c[2], c[3]),
                _ => throw new FormatException($"unknown role '{c[4]}'")
            });
        });
        return list;
    }

    public void SaveUsers(List<User> users) =>
        WriteRecords("Users.txt", "ID | Username | Password | Email | Role",
            users.Select(u => $"{u.Id} | {u.Username} | {u.Password} | {u.Email} | {u.Role.ToString().ToLowerInvariant()}"));

    public List<Movie> LoadMovies()
    {
        var list = new List<Movie>();
        ReadRecords("Movies.txt", 5, c =>
            list.Add(new Movie(c[0], c[1], c[2], int.Parse(c[3], CultureInfo.InvariantCulture), c[4])));
        return list;
    }

    public void SaveMovies(List<Movie> movies) =>
        WriteRecords("Movies.txt", "MovieID | Title | Genre | DurationMinutes | AgeRating",
            movies.Select(m => $"{m.MovieId} | {m.Title} | {m.Genre} | {m.DurationMinutes} | {m.AgeRating}"));

    public List<Hall> LoadHalls()
    {
        var list = new List<Hall>();
        ReadRecords("Halls.txt", 5, c =>
            list.Add(new Hall(c[0], c[1],
                int.Parse(c[2], CultureInfo.InvariantCulture),
                int.Parse(c[3], CultureInfo.InvariantCulture),
                int.Parse(c[4], CultureInfo.InvariantCulture))));
        return list;
    }

    public List<Session> LoadSessions(List<Movie> movies, List<Hall> halls)
    {
        var list = new List<Session>();
        ReadRecords("Sessions.txt", 7, c =>
        {
            var movie = movies.FirstOrDefault(m => m.MovieId == c[1]) ?? throw new FormatException($"movie '{c[1]}' does not exist");
            var hall = halls.FirstOrDefault(h => h.HallId == c[2]) ?? throw new FormatException($"hall '{c[2]}' does not exist");
            list.Add(new Session(c[0], movie, hall,
                DateTime.ParseExact(c[3], DateFormat, CultureInfo.InvariantCulture),
                ParsePrice(c[4]), ParsePrice(c[5]),
                Enum.Parse<SessionStatus>(c[6], ignoreCase: true)));
        });
        return list;
    }

    public void SaveSessions(List<Session> sessions) =>
        WriteRecords("Sessions.txt", "SessionID | MovieID | HallID | StartDateTime | StandardPrice | VipPrice | Status",
            sessions.Select(s => $"{s.SessionId} | {s.Movie.MovieId} | {s.Hall.HallId} | " +
                                 $"{s.StartTime.ToString(DateFormat, CultureInfo.InvariantCulture)} | " +
                                 $"{FormatPrice(s.StandardPrice)} | {FormatPrice(s.VipPrice)} | {s.Status}"));

    public List<Booking> LoadBookings(List<User> users, List<Session> sessions)
    {
        var list = new List<Booking>();
        ReadRecords("Bookings.txt", 9, c =>
        {
            int userId = int.Parse(c[1], CultureInfo.InvariantCulture);
            var user = users.FirstOrDefault(u => u.Id == userId) ?? throw new FormatException($"user '{c[1]}' does not exist");
            var session = sessions.FirstOrDefault(s => s.SessionId == c[2]) ?? throw new FormatException($"session '{c[2]}' does not exist");
            list.Add(new Booking(c[0], user, session,
                int.Parse(c[3], CultureInfo.InvariantCulture), int.Parse(c[4], CultureInfo.InvariantCulture),
                Enum.Parse<TicketType>(c[5], ignoreCase: true), ParsePrice(c[6]), c[7],
                Enum.Parse<BookingStatus>(c[8], ignoreCase: true)));
        });
        return list;
    }

    public void SaveBookings(List<Booking> bookings) =>
        WriteRecords("Bookings.txt", "BookingID | UserID | SessionID | Row | Seat | TicketType | Price | TicketCode | Status",
            bookings.Select(b => $"{b.BookingId} | {b.User.Id} | {b.Session.SessionId} | {b.Row} | {b.SeatNumber} | " +
                                 $"{(b.TicketType == TicketType.Vip ? "VIP" : "Standard")} | {FormatPrice(b.Price)} | {b.TicketCode} | {b.Status}"));

    public string? ReadAdminKey() =>
        ReadLines("admin.key").Select(l => l.Trim()).FirstOrDefault(l => l.Length > 0 && !l.StartsWith("//"));

    private static string FormatPrice(decimal p) => p.ToString("F2", CultureInfo.InvariantCulture) + " ₾";

    private static decimal ParsePrice(string s) =>
        decimal.Parse(s.Replace("₾", "").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture);

    private string[] ReadLines(string fileName)
    {
        var path = Path.Combine(_dir, fileName);
        try
        {
            if (!File.Exists(path))
            {
                _log.Warning($"Data file not found: {fileName}. Starting with empty data.");
                return Array.Empty<string>();
            }
            return File.ReadAllLines(path, Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _log.Error($"Cannot read file {fileName}.", ex);
            return Array.Empty<string>();
        }
    }

    private void ReadRecords(string fileName, int columnCount, Action<string[]> addRecord)
    {
        int lineNo = 0;
        foreach (var raw in ReadLines(fileName))
        {
            lineNo++;
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("//")) continue;

            try
            {
                var columns = line.Split(Validation.Separator).Select(c => c.Trim()).ToArray();
                if (columns.Length != columnCount)
                    throw new FormatException($"expected {columnCount} columns but found {columns.Length}");
                addRecord(columns);
            }
            catch (Exception ex)
            {
                _log.Error($"Corrupted record skipped: {fileName}, line {lineNo}.", ex);
            }
        }
    }

    private void WriteRecords(string fileName, string header, IEnumerable<string> lines)
    {
        var path = Path.Combine(_dir, fileName);
        var temp = path + ".tmp";
        try
        {
            File.WriteAllLines(temp, new[] { "// " + header }.Concat(lines), new UTF8Encoding(false));
            File.Move(temp, path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _log.Error($"Cannot write file {fileName}.", ex);
            throw new CinemaException($"Data could not be saved to {fileName}.");
        }
    }

    private void CreateDefaultFilesIfMissing()
    {
        var d1 = DateTime.Today.AddDays(1);
        var d2 = DateTime.Today.AddDays(2);

        Seed("Users.txt", "// ID | Username | Password | Email | Role",
            "1001 | nino88 | pass123 | nino@example.com | customer",
            "9001 | cinema_admin | adminPass | admin@cinemago.ge | admin");
        Seed("admin.key", "// Secret key required for administrator login (in addition to the password). CHANGE IT!",
            "CG-ADMIN");
        Seed("Halls.txt", "// HallID | Name | Rows | SeatsPerRow | VipRows (last N rows)",
            "H1 | Hall 1 | 6 | 8 | 2",
            "H2 | Hall 2 | 8 | 10 | 3");
        Seed("Movies.txt", "// MovieID | Title | Genre | DurationMinutes | AgeRating",
            "M01 | Dune | Sci-Fi | 166 | 12+",
            "M02 | The Holdovers | Drama | 133 | 12+",
            "M03 | Inside Out 2 | Animation | 96 | 6+");
        Seed("Sessions.txt", "// SessionID | MovieID | HallID | StartDateTime | StandardPrice | VipPrice | Status",
            $"S101 | M01 | H1 | {d1:yyyy-MM-dd} 19:30 | 18.00 ₾ | 30.00 ₾ | Active",
            $"S102 | M02 | H2 | {d1:yyyy-MM-dd} 20:00 | 15.00 ₾ | 25.00 ₾ | Active",
            $"S103 | M03 | H1 | {d2:yyyy-MM-dd} 16:00 | 12.00 ₾ | 20.00 ₾ | Active");
        Seed("Bookings.txt", "// BookingID | UserID | SessionID | Row | Seat | TicketType | Price | TicketCode | Status");
    }

    private void Seed(string fileName, params string[] lines)
    {
        var path = Path.Combine(_dir, fileName);
        if (!File.Exists(path)) File.WriteAllLines(path, lines, new UTF8Encoding(false));
    }
}
