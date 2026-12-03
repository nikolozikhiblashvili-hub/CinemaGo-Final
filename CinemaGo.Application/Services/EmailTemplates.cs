using System.Globalization;

namespace CinemaGo.Application;

public static class EmailTemplates
{
    public static (string Subject, string Body) VerificationCode(string username, string code, int validMinutes) => (
        "CinemaGo verification code",
        $"""
        Hello {username},

        Your CinemaGo verification code is: {code}

        The code is valid for {validMinutes} minutes.
        If you did not try to register, just ignore this email.

        CinemaGo
        """);

    public static (string Subject, string Body) TicketPurchased(User user, Ticket t) => (
        $"CinemaGo ticket {t.TicketCode}",
        $"""
        Hello {user.Username},

        Thank you for your purchase! Your ticket details:

        Movie  : {t.MovieTitle}
        Session: {t.StartTime:yyyy-MM-dd HH:mm}
        Hall   : {t.HallName}
        Seat   : Row {t.Row}, Seat {t.SeatNumber} ({t.Type})
        Price  : {t.FinalPrice.ToString("F2", CultureInfo.InvariantCulture)} ₾
        Code   : {t.TicketCode}

        Enjoy the movie!
        CinemaGo
        """);

    public static (string Subject, string Body) SessionCancelled(Booking b) => (
        "CinemaGo: your session was cancelled",
        $"""
        Hello {b.User.Username},

        We are sorry, but the session "{b.Session.Movie.Title}" ({b.Session.StartTime:yyyy-MM-dd HH:mm}, {b.Session.Hall.Name}) has been cancelled.
        Your booking {b.BookingId} (Row {b.Row}, Seat {b.SeatNumber}) was cancelled automatically.

        CinemaGo
        """);
}
