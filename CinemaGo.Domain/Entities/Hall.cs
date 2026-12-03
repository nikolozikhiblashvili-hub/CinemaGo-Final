namespace CinemaGo.Domain;

public class Hall
{
    public string HallId { get; }
    public string Name { get; }
    public int Rows { get; }
    public int SeatsPerRow { get; }

    public int VipRows { get; }

    public Hall(string hallId, string name, int rows, int seatsPerRow, int vipRows)
    {
        HallId = Validation.NotEmpty(hallId, "Hall ID");
        Name = Validation.NotEmpty(name, "Hall name");
        Rows = Validation.Positive(rows, "Rows");
        SeatsPerRow = Validation.Positive(seatsPerRow, "Seats per row");
        if (vipRows < 0 || vipRows > rows) throw new CinemaException("VIP rows count is invalid.");
        VipRows = vipRows;
    }

    public SeatType SeatTypeForRow(int row) => row > Rows - VipRows ? SeatType.Vip : SeatType.Standard;
}
