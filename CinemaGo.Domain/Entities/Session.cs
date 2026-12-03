namespace CinemaGo.Domain;

public class Session
{
    private readonly List<Seat> _seats = new();

    public string SessionId { get; }
    public Movie Movie { get; }
    public Hall Hall { get; }
    public DateTime StartTime { get; }
    public decimal StandardPrice { get; }
    public decimal VipPrice { get; }
    public SessionStatus Status { get; private set; }
    public IReadOnlyList<Seat> Seats => _seats;

    public Session(string sessionId, Movie movie, Hall hall, DateTime startTime,
                   decimal standardPrice, decimal vipPrice, SessionStatus status = SessionStatus.Active)
    {
        SessionId = Validation.NotEmpty(sessionId, "Session ID");
        Movie = movie;
        Hall = hall;
        StartTime = startTime;
        StandardPrice = Validation.Positive(standardPrice, "Standard price");
        VipPrice = Validation.Positive(vipPrice, "VIP price");
        Status = status;

        for (int row = 1; row <= hall.Rows; row++)
            for (int number = 1; number <= hall.SeatsPerRow; number++)
                _seats.Add(new Seat(row, number, hall.SeatTypeForRow(row)));
    }

    public bool IsActive => Status == SessionStatus.Active;
    public int FreeSeatsCount => _seats.Count(s => s.IsFree);

    public Seat? GetSeat(int row, int number) =>
        _seats.FirstOrDefault(s => s.Row == row && s.Number == number);

    public decimal PriceFor(SeatType type) => type == SeatType.Vip ? VipPrice : StandardPrice;

    public void Cancel() => Status = SessionStatus.Cancelled;
}
