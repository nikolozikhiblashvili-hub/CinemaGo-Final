namespace CinemaGo.Domain;

public enum UserRole { Customer, Admin }
public enum SeatType { Standard, Vip }
public enum SeatStatus { Free, Booked }
public enum SessionStatus { Active, Cancelled }
public enum BookingStatus { Reserved, Confirmed, Cancelled }
public enum TicketType { Standard, Vip }

public enum MenuAction
{
    ViewSessions, SearchSessions, ViewSeatMap, BookSeat, BuyTicket, CancelBooking, MyBookings,
    AddMovie, EditMovie, DeleteMovie, CreateSession, CancelSession, Statistics,
    Logout
}
