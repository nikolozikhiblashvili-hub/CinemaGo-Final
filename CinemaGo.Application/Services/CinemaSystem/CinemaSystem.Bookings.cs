using System.Security.Cryptography;
using System.Text;

namespace CinemaGo.Application;

public partial class CinemaSystem
{
    public Booking Reserve(User user, string sessionId, int row, int seatNumber)
    {
        var session = GetSession(sessionId);
        if (!session.IsActive) throw new CinemaException("The session is cancelled.");
        if (session.StartTime <= DateTime.Now) throw new CinemaException("The session has already started.");

        var seat = session.GetSeat(row, seatNumber)
            ?? throw new CinemaException($"Seat does not exist. Rows: 1-{session.Hall.Rows}, seats per row: 1-{session.Hall.SeatsPerRow}.");

        if (_bookings.Any(b => b.IsActive && b.Session == session && b.Row == row && b.SeatNumber == seatNumber))
            throw new CinemaException("This seat already has an active booking.");

        seat.Book();

        var type = seat.Type == SeatType.Vip ? TicketType.Vip : TicketType.Standard;
        var booking = new Booking(NextId("B", _bookings.Select(b => b.BookingId), 501), user, session,
                                  row, seatNumber, type, session.PriceFor(seat.Type), "", BookingStatus.Reserved);
        _bookings.Add(booking);
        _files.SaveBookings(_bookings);
        _log.Info($"Booking created: {booking.BookingId} user={user.Username} session={session.SessionId} row={row} seat={seatNumber}.");
        return booking;
    }

    public PurchaseResult Purchase(User user, string bookingId, string? promoCode)
    {
        var booking = FindOwnBooking(user, bookingId);
        if (booking.Status == BookingStatus.Cancelled) throw new CinemaException("The booking is cancelled.");
        if (booking.Status == BookingStatus.Confirmed) throw new CinemaException("The ticket is already purchased.");
        if (!booking.Session.IsActive) throw new CinemaException("The session is cancelled.");
        if (booking.Session.StartTime <= DateTime.Now) throw new CinemaException("The session has already started.");

        decimal discount = GetDiscountPercent(promoCode);
        var usedCodes = _bookings.Select(b => b.TicketCode).Where(c => c.Length > 0).ToHashSet();
        var code = NewTicketCode(usedCodes);

        var ticket = Ticket.Create(booking, code, discount);
        booking.ConfirmPurchase(code, ticket.FinalPrice);
        _files.SaveBookings(_bookings);
        _log.Info($"Ticket purchased: booking={booking.BookingId} code={code} price={ticket.FinalPrice:F2} user={user.Username}.");

        var (subject, body) = EmailTemplates.TicketPurchased(user, ticket);
        bool sent = _email.Send(user.Email, subject, body);
        return new PurchaseResult(ticket, sent);
    }

    public void CancelBooking(User user, string bookingId)
    {
        var booking = FindOwnBooking(user, bookingId);
        if (!booking.IsActive) throw new CinemaException("The booking is already cancelled.");

        booking.Cancel();
        booking.Session.GetSeat(booking.Row, booking.SeatNumber)?.Cancel();
        _files.SaveBookings(_bookings);
        _log.Info($"Booking cancelled: {booking.BookingId} user={user.Username}.");
    }

    public List<Booking> GetUserBookings(User user, bool activeOnly = false) =>
        _bookings
            .Where(b => b.User == user && (!activeOnly || b.IsActive))
            .OrderBy(b => b.Session.StartTime)
            .ToList();

    private Booking FindOwnBooking(User user, string bookingId)
    {
        var booking = _bookings.FirstOrDefault(b => b.BookingId.Equals(bookingId.Trim(), StringComparison.OrdinalIgnoreCase))
                      ?? throw new CinemaException($"Booking '{bookingId}' was not found.");
        if (booking.User != user) throw new CinemaException("This booking belongs to another user.");
        return booking;
    }

    private static decimal GetDiscountPercent(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return 0m;
        if (PromoCodes.TryGetValue(code.Trim(), out var percent)) return percent;
        throw new CinemaException("Promo code is invalid.");
    }
}
