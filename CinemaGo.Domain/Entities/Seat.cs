namespace CinemaGo.Domain;

public class Seat
{
    public int Row { get; }
    public int Number { get; }
    public SeatType Type { get; }
    public SeatStatus Status { get; private set; } = SeatStatus.Free;

    public Seat(int row, int number, SeatType type)
    {
        Row = row;
        Number = number;
        Type = type;
    }

    public bool IsFree => Status == SeatStatus.Free;

    public void Book()
    {
        if (Status == SeatStatus.Booked)
            throw new CinemaException($"Seat row {Row}, number {Number} is already taken.");
        Status = SeatStatus.Booked;
    }

    public void Cancel()
    {
        if (Status == SeatStatus.Free)
            throw new CinemaException($"Seat row {Row}, number {Number} is not booked.");
        Status = SeatStatus.Free;
    }
}
