namespace CinemaGo.Application;

public interface ILogger
{
    void Info(string message);
    void Warning(string message);
    void Error(string message, Exception? exception = null);
}

public interface IEmailService
{
    bool Send(string toEmail, string subject, string body);
}

public interface IFileManager
{
    List<User> LoadUsers();
    void SaveUsers(List<User> users);

    List<Movie> LoadMovies();
    void SaveMovies(List<Movie> movies);

    List<Hall> LoadHalls();

    List<Session> LoadSessions(List<Movie> movies, List<Hall> halls);
    void SaveSessions(List<Session> sessions);

    List<Booking> LoadBookings(List<User> users, List<Session> sessions);
    void SaveBookings(List<Booking> bookings);

    string? ReadAdminKey();
}
