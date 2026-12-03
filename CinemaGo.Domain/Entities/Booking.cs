namespace CinemaGo.Domain;

public class Booking
{
    public string BookingId { get; }
    public User User { get; }
    public Session Session { get; }
    public int Row { get; }
    public int SeatNumber { get; }
    public TicketType TicketType { get; }
    public decimal Price { get; private set; }
    public string TicketCode { get; private set; }
    public BookingStatus Status { get; private set; }

    public Booking(string bookingId, User user, Session session, int row, int seatNumber,
                   TicketType ticketType, decimal price, string ticketCode, BookingStatus status)
    {
        BookingId = Validation.NotEmpty(bookingId, "Booking ID");
        User = user;
        Session = session;
        Row = Validation.Positive(row, "Row");
        SeatNumber = Validation.Positive(seatNumber, "Seat number");
        TicketType = ticketType;
        Price = Validation.Positive(price, "Price");
        TicketCode = ticketCode ?? "";
        Status = status;
    }

    public bool IsActive => Status != BookingStatus.Cancelled;

    public void ConfirmPurchase(string ticketCode, decimal finalPrice)
    {
        if (Status != BookingStatus.Reserved)
            throw new CinemaException("Only a reserved booking can be purchased.");
        TicketCode = Validation.NotEmpty(ticketCode, "Ticket code");
        Price = Validation.Positive(finalPrice, "Final price");
        Status = BookingStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status == BookingStatus.Cancelled)
            throw new CinemaException("Booking is already cancelled.");
        Status = BookingStatus.Cancelled;
    }
}
