using static CinemaGo.UI.ConsoleHelper;

namespace CinemaGo.UI;

public class SessionScreens
{
    private readonly CinemaSystem _system;

    public SessionScreens(CinemaSystem system) => _system = system;

    public void ShowAll(bool onlyUpcoming) => Show(_system.FindSessions(onlyUpcoming: onlyUpcoming));

    public void Search(bool onlyUpcoming)
    {
        Title("Search sessions");
        var genre = ReadString("Genre (Enter = any)", allowEmpty: true);
        var title = ReadString("Movie title (Enter = any)", allowEmpty: true);
        var date = ReadOptionalDate("Date");
        Show(_system.FindSessions(genre, title, date, onlyUpcoming));
    }

    public Session Pick(bool onlyUpcoming)
    {
        ShowAll(onlyUpcoming);
        return _system.GetSession(ReadString("\nEnter session ID"));
    }

    public void ShowSeatMap(bool onlyUpcoming) => SeatMap.Render(Pick(onlyUpcoming));

    public static void Show(List<Session> sessions)
    {
        Title("Sessions");
        if (sessions.Count == 0) { Info("No sessions found."); return; }

        Console.WriteLine($"{"ID",-6}{"Movie",-20}{"Genre",-11}{"Min",-5}{"Age",-5}{"Date & time",-18}{"Hall",-8}{"Std",-9}{"VIP",-9}{"Free",-8}Status");
        foreach (var s in sessions)
            Console.WriteLine($"{s.SessionId,-6}{Cut(s.Movie.Title, 19),-20}{Cut(s.Movie.Genre, 10),-11}{s.Movie.DurationMinutes,-5}{s.Movie.AgeRating,-5}" +
                              $"{s.StartTime:yyyy-MM-dd HH:mm}  {Cut(s.Hall.Name, 7),-8}{s.StandardPrice,6:F2} ₾ {s.VipPrice,6:F2} ₾ " +
                              $"{s.FreeSeatsCount + "/" + s.Seats.Count,-8}{s.Status}");
    }
}
