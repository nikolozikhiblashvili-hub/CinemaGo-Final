using System.Text;

namespace CinemaGo.UI;

public static class SeatMap
{
    public static void Render(Session session)
    {
        var hall = session.Hall;
        ConsoleHelper.Title($"{session.Movie.Title} | {session.StartTime:yyyy-MM-dd HH:mm} | {hall.Name}");

        int width = hall.SeatsPerRow * 4 + 6;
        Console.WriteLine("SCREEN".PadLeft((width + 6) / 2).PadRight(width));
        Console.WriteLine(new string('▔', width));

        var header = new StringBuilder("      ");
        for (int n = 1; n <= hall.SeatsPerRow; n++) header.Append(n.ToString().PadLeft(2).PadRight(4));
        Console.WriteLine(header);

        for (int row = 1; row <= hall.Rows; row++)
        {
            Console.Write($"Row {row,-2} ");
            for (int n = 1; n <= hall.SeatsPerRow; n++)
            {
                var seat = session.GetSeat(row, n)!;
                var (text, color) = !seat.IsFree ? ("[X]", ConsoleColor.Red)
                    : seat.Type == SeatType.Vip ? ("[V]", ConsoleColor.Yellow)
                    : ("[O]", ConsoleColor.Green);
                var old = Console.ForegroundColor;
                Console.ForegroundColor = color;
                Console.Write(text + " ");
                Console.ForegroundColor = old;
            }
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine($"[O] free   [X] taken   [V] free VIP   |   Free seats: {session.FreeSeatsCount}/{session.Seats.Count}");
        Console.WriteLine($"Standard: {session.StandardPrice:F2} ₾   VIP: {session.VipPrice:F2} ₾");
    }
}
