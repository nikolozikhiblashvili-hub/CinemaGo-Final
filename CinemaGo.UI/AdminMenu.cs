using static CinemaGo.UI.ConsoleHelper;

namespace CinemaGo.UI;

public class AdminMenu
{
    private readonly CinemaSystem _system;
    private readonly ILogger _log;
    private readonly SessionScreens _sessions;

    public AdminMenu(CinemaSystem system, ILogger log)
    {
        _system = system;
        _log = log;
        _sessions = new SessionScreens(system);
    }

    public void Run(User user)
    {
        while (true)
        {
            var menu = user.DisplayMenu();
            Title($"Admin menu — {user.Username}");
            for (int i = 0; i < menu.Count; i++) Console.WriteLine($"{i + 1}. {menu[i].Title}");

            var choice = menu[ReadInt("Choose", 1, menu.Count) - 1];
            if (choice.Action == MenuAction.Logout)
            {
                _system.Logout(user);
                return;
            }

            Safe(() => Execute(choice.Action), _log);
            Pause();
        }
    }

    private void Execute(MenuAction action)
    {
        switch (action)
        {
            case MenuAction.ViewSessions: _sessions.ShowAll(onlyUpcoming: false); break;
            case MenuAction.SearchSessions: _sessions.Search(onlyUpcoming: false); break;
            case MenuAction.ViewSeatMap: _sessions.ShowSeatMap(onlyUpcoming: false); break;
            case MenuAction.AddMovie: AddMovie(); break;
            case MenuAction.EditMovie: EditMovie(); break;
            case MenuAction.DeleteMovie: DeleteMovie(); break;
            case MenuAction.CreateSession: CreateSession(); break;
            case MenuAction.CancelSession: CancelSession(); break;
            case MenuAction.Statistics: Statistics(); break;
        }
    }

    private void ShowMovies()
    {
        Title("Movies");
        Console.WriteLine($"{"ID",-6}{"Title",-25}{"Genre",-12}{"Min",-6}Age");
        foreach (var m in _system.GetMovies())
            Console.WriteLine($"{m.MovieId,-6}{Cut(m.Title, 24),-25}{Cut(m.Genre, 11),-12}{m.DurationMinutes,-6}{m.AgeRating}");
    }

    private void AddMovie()
    {
        Title("Add movie");
        var title = ReadString("Title");
        var genre = ReadString("Genre");
        var duration = ReadInt("Duration (minutes)", 1, 600);
        var age = ReadString("Age rating (e.g. 12+)");

        var movie = _system.AddMovie(title, genre, duration, age);
        Success($"✓ Movie added with ID {movie.MovieId}.");
    }

    private void EditMovie()
    {
        ShowMovies();
        var movie = _system.GetMovie(ReadString("\nMovie ID to edit"));
        Info("Press Enter to keep the current value.");

        var title = ReadString($"Title [{movie.Title}]", allowEmpty: true);
        var genre = ReadString($"Genre [{movie.Genre}]", allowEmpty: true);
        var duration = ReadOptionalInt($"Duration [{movie.DurationMinutes}]");
        var age = ReadString($"Age rating [{movie.AgeRating}]", allowEmpty: true);

        _system.UpdateMovie(movie.MovieId,
            title.Length > 0 ? title : movie.Title,
            genre.Length > 0 ? genre : movie.Genre,
            duration ?? movie.DurationMinutes,
            age.Length > 0 ? age : movie.AgeRating);
        Success("✓ Movie updated.");
    }

    private void DeleteMovie()
    {
        ShowMovies();
        var id = ReadString("\nMovie ID to delete");
        if (!Confirm($"Delete movie {id}?")) return;

        _system.DeleteMovie(id);
        Success("✓ Movie deleted.");
    }

    private void CreateSession()
    {
        ShowMovies();
        Title("Halls");
        foreach (var h in _system.GetHalls())
            Console.WriteLine($"{h.HallId,-5}{h.Name,-12}{h.Rows} rows × {h.SeatsPerRow} seats, last {h.VipRows} rows VIP");

        var movieId = ReadString("\nMovie ID");
        var hallId = ReadString("Hall ID");
        var start = ReadDateTime("Start");
        var standard = ReadDecimal("Standard price (₾)");
        var vip = ReadDecimal("VIP price (₾)");

        var session = _system.CreateSession(movieId, hallId, start, standard, vip);
        Success($"✓ Session {session.SessionId} created.");
    }

    private void CancelSession()
    {
        SessionScreens.Show(_system.FindSessions(onlyUpcoming: true));
        var id = ReadString("\nSession ID to cancel");
        if (!Confirm($"Cancel session {id}? All its bookings will be cancelled and customers notified")) return;

        int count = _system.CancelSession(id);
        Success($"✓ Session cancelled. Bookings cancelled automatically: {count}.");
    }

    private void Statistics()
    {
        Title("Statistics");
        Console.WriteLine($"Free seats in all upcoming sessions: {_system.TotalFreeSeats()}");

        var ranking = _system.GetPopularity();
        if (ranking.Count == 0) { Info("No bookings yet."); return; }

        Console.WriteLine($"Most popular movie: {ranking[0].Title} ({ranking[0].Bookings} bookings)");
        Console.WriteLine("\nRanking:");
        for (int i = 0; i < ranking.Count; i++)
            Console.WriteLine($"  {i + 1}. {ranking[i].Title} — {ranking[i].Bookings}");
    }
}
