using static CinemaGo.UI.ConsoleHelper;

namespace CinemaGo.UI;

public class CustomerMenu
{
    private readonly CinemaSystem _system;
    private readonly ILogger _log;
    private readonly SessionScreens _sessions;

    public CustomerMenu(CinemaSystem system, ILogger log)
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
            Title($"Customer menu — {user.Username}");
            for (int i = 0; i < menu.Count; i++) Console.WriteLine($"{i + 1}. {menu[i].Title}");

            var choice = menu[ReadInt("Choose", 1, menu.Count) - 1];
            if (choice.Action == MenuAction.Logout)
            {
                _system.Logout(user);
                return;
            }

            Safe(() => Execute(user, choice.Action), _log);
            Pause();
        }
    }

    private void Execute(User user, MenuAction action)
    {
        switch (action)
        {
            case MenuAction.ViewSessions: _sessions.ShowAll(onlyUpcoming: true); break;
            case MenuAction.SearchSessions: _sessions.Search(onlyUpcoming: true); break;
            case MenuAction.ViewSeatMap: _sessions.ShowSeatMap(onlyUpcoming: true); break;
            case MenuAction.BookSeat: BookSeat(user); break;
            case MenuAction.BuyTicket: BuyTicket(user); break;
            case MenuAction.CancelBooking: CancelBooking(user); break;
            case MenuAction.MyBookings: ShowBookings(_system.GetUserBookings(user)); break;
        }
    }

    private void BookSeat(User user)
    {
        var session = _sessions.Pick(onlyUpcoming: true);
        SeatMap.Render(session);

        int row = ReadInt("Row", 1, session.Hall.Rows);
        int seat = ReadInt("Seat number", 1, session.Hall.SeatsPerRow);

        var booking = _system.Reserve(user, session.SessionId, row, seat);
        Success($"✓ Booked! Booking ID: {booking.BookingId}, {booking.TicketType} seat, price {booking.Price:F2} ₾");

        if (Confirm("Buy the ticket now?"))
            Purchase(user, booking.BookingId);
    }

    private void BuyTicket(User user)
    {
        var reserved = _system.GetUserBookings(user, activeOnly: true).Where(b => b.Status == BookingStatus.Reserved).ToList();
        if (reserved.Count == 0) { Info("You have no reserved (unpaid) bookings."); return; }

        ShowBookings(reserved);
        Purchase(user, ReadString("\nEnter booking ID"));
    }

    private void Purchase(User user, string bookingId)
    {
        var promo = ReadString("Promo code (Enter = none; try STUDENT)", allowEmpty: true);
        var result = _system.Purchase(user, bookingId, promo);

        Success("✓ Ticket purchased!");
        Console.WriteLine(result.Ticket.PrintTicket());
        if (result.EmailSent) Success($"A confirmation email was sent to {user.Email}.");
        else Info("Email could not be sent (SMTP not configured or failed - see the log). Your ticket is still valid.");
    }

    private void CancelBooking(User user)
    {
        var active = _system.GetUserBookings(user, activeOnly: true);
        if (active.Count == 0) { Info("You have no active bookings."); return; }

        ShowBookings(active);
        var id = ReadString("\nEnter booking ID to cancel");
        if (!Confirm($"Cancel booking {id}?")) return;

        _system.CancelBooking(user, id);
        Success("✓ Booking cancelled, the seat is free again.");
    }

    private static void ShowBookings(List<Booking> bookings)
    {
        Title("Bookings");
        if (bookings.Count == 0) { Info("Nothing to show."); return; }

        Console.WriteLine($"{"ID",-7}{"Session",-8}{"Movie",-20}{"Date & time",-18}{"Seat",-10}{"Type",-10}{"Price",-11}{"Code",-11}Status");
        foreach (var b in bookings)
            Console.WriteLine($"{b.BookingId,-7}{b.Session.SessionId,-8}{Cut(b.Session.Movie.Title, 19),-20}{b.Session.StartTime:yyyy-MM-dd HH:mm}  " +
                              $"R{b.Row}/S{b.SeatNumber,-6}{b.TicketType,-10}{b.Price,6:F2} ₾  {b.TicketCode,-11}{b.Status}");
    }
}
