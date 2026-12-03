namespace CinemaGo.Domain;

public record MenuOption(MenuAction Action, string Title);

public abstract class User
{
    public int Id { get; }
    public string Username { get; }
    public string Email { get; }
    public string Password { get; }
    public abstract UserRole Role { get; }

    protected User(int id, string username, string password, string email)
    {
        Id = Validation.Positive(id, "User ID");
        Username = Validation.NotEmpty(username, "Username");
        Password = Validation.NotEmpty(password, "Password");
        Email = Validation.Email(email);
    }

    public bool CheckPassword(string password) => Password == password;

    public abstract List<MenuOption> DisplayMenu();
}

public class Customer : User
{
    public Customer(int id, string username, string password, string email)
        : base(id, username, password, email) { }

    public override UserRole Role => UserRole.Customer;

    public override List<MenuOption> DisplayMenu() => new()
    {
        new(MenuAction.ViewSessions, "Browse movies & sessions"),
        new(MenuAction.SearchSessions, "Search sessions (genre / movie / date)"),
        new(MenuAction.ViewSeatMap, "View hall seat map"),
        new(MenuAction.BookSeat, "Book a seat"),
        new(MenuAction.BuyTicket, "Buy ticket for a booking"),
        new(MenuAction.CancelBooking, "Cancel my booking"),
        new(MenuAction.MyBookings, "My bookings & tickets"),
        new(MenuAction.Logout, "Logout")
    };
}

public class Admin : User
{
    public Admin(int id, string username, string password, string email)
        : base(id, username, password, email) { }

    public override UserRole Role => UserRole.Admin;

    public override List<MenuOption> DisplayMenu() => new()
    {
        new(MenuAction.ViewSessions, "Browse all sessions"),
        new(MenuAction.SearchSessions, "Search sessions (genre / movie / date)"),
        new(MenuAction.ViewSeatMap, "View hall seat map"),
        new(MenuAction.AddMovie, "Add movie"),
        new(MenuAction.EditMovie, "Edit movie"),
        new(MenuAction.DeleteMovie, "Delete movie"),
        new(MenuAction.CreateSession, "Create session"),
        new(MenuAction.CancelSession, "Cancel session"),
        new(MenuAction.Statistics, "Statistics"),
        new(MenuAction.Logout, "Logout")
    };
}
