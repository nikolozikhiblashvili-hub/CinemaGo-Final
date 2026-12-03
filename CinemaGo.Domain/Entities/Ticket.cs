using System.Globalization;
using System.Text;

namespace CinemaGo.Domain;

public record PurchaseResult(Ticket Ticket, bool EmailSent);

public abstract class Ticket
{
    public string TicketCode { get; }
    public string MovieTitle { get; }
    public string HallName { get; }
    public DateTime StartTime { get; }
    public int Row { get; }
    public int SeatNumber { get; }
    public decimal BasePrice { get; }
    public decimal DiscountPercent { get; }

    public decimal FinalPrice { get; private set; }
    public abstract TicketType Type { get; }

    protected Ticket(string ticketCode, Booking booking, decimal basePrice, decimal discountPercent)
    {
        if (basePrice <= 0) throw new CinemaException("Ticket price must be positive.");
        if (discountPercent < 0 || discountPercent > 100)
            throw new CinemaException("Discount must be between 0 and 100 percent.");

        TicketCode = ticketCode;
        MovieTitle = booking.Session.Movie.Title;
        HallName = booking.Session.Hall.Name;
        StartTime = booking.Session.StartTime;
        Row = booking.Row;
        SeatNumber = booking.SeatNumber;
        BasePrice = basePrice;
        DiscountPercent = discountPercent;
    }

    public static Ticket Create(Booking booking, string ticketCode, decimal discountPercent)
    {
        var seatType = booking.TicketType == TicketType.Vip ? SeatType.Vip : SeatType.Standard;
        var basePrice = booking.Session.PriceFor(seatType);

        Ticket ticket = booking.TicketType == TicketType.Vip
            ? new VipTicket(ticketCode, booking, basePrice, discountPercent)
            : new StandardTicket(ticketCode, booking, basePrice, discountPercent);

        ticket.FinalPrice = ticket.CalculatePrice();
        return ticket;
    }

    protected decimal ApplyDiscount(decimal percent) =>
        Math.Max(0m, Math.Round(BasePrice * (1 - percent / 100m), 2, MidpointRounding.AwayFromZero));

    public abstract decimal CalculatePrice();

    public abstract string PrintTicket();

    protected string Body(string title)
    {
        var sb = new StringBuilder();
        sb.AppendLine("┌──────────────────────────────────────────┐");
        sb.AppendLine($"  {title}");
        sb.AppendLine("├──────────────────────────────────────────┤");
        sb.AppendLine($"  Movie : {MovieTitle}");
        sb.AppendLine($"  Date  : {StartTime:yyyy-MM-dd HH:mm}");
        sb.AppendLine($"  Hall  : {HallName}");
        sb.AppendLine($"  Seat  : Row {Row}, Seat {SeatNumber}");
        sb.AppendLine($"  Price : {FinalPrice.ToString("F2", CultureInfo.InvariantCulture)} ₾" +
                      (DiscountPercent > 0 ? $"  (discount {DiscountPercent:0.##}%)" : ""));
        sb.AppendLine($"  Code  : {TicketCode}");
        sb.Append("└──────────────────────────────────────────┘");
        return sb.ToString();
    }
}

public class StandardTicket : Ticket
{
    public StandardTicket(string ticketCode, Booking booking, decimal basePrice, decimal discountPercent)
        : base(ticketCode, booking, basePrice, discountPercent) { }

    public override TicketType Type => TicketType.Standard;

    public override decimal CalculatePrice() => ApplyDiscount(DiscountPercent);

    public override string PrintTicket() => Body("CINEMAGO — STANDARD TICKET");
}

public class VipTicket : Ticket
{
    public const decimal MaxDiscountPercent = 20m;

    public VipTicket(string ticketCode, Booking booking, decimal basePrice, decimal discountPercent)
        : base(ticketCode, booking, basePrice, discountPercent) { }

    public override TicketType Type => TicketType.Vip;

    public override decimal CalculatePrice() => ApplyDiscount(Math.Min(DiscountPercent, MaxDiscountPercent));

    public override string PrintTicket() => Body("CINEMAGO — ★ VIP TICKET ★");
}
