using System.Globalization;

namespace CinemaGo.UI;

public static class ConsoleHelper
{
    public static void Title(string text)
    {
        Console.WriteLine();
        Console.WriteLine($"═══ {text} ═══");
    }

    public static void Success(string text) => Write(text, ConsoleColor.Green);
    public static void Error(string text) => Write(text, ConsoleColor.Red);
    public static void Info(string text) => Write(text, ConsoleColor.Cyan);

    private static void Write(string text, ConsoleColor color)
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = old;
    }

    public static string ReadString(string prompt, bool allowEmpty = false)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            var input = ReadLine().Trim();
            if (allowEmpty || input.Length > 0) return input;
            Error("Value must not be empty.");
        }
    }

    public static string ReadPassword(string prompt)
    {
        Console.Write($"{prompt}: ");
        var buffer = new System.Text.StringBuilder();
        if (Console.IsInputRedirected) return ReadLine();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return buffer.ToString(); }
            if (key.Key == ConsoleKey.Backspace && buffer.Length > 0) { buffer.Length--; Console.Write("\b \b"); }
            else if (!char.IsControl(key.KeyChar)) { buffer.Append(key.KeyChar); Console.Write('*'); }
        }
    }

    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            if (int.TryParse(ReadLine()?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v)
                && v >= min && v <= max) return v;
            Error(max == int.MaxValue ? "Please enter a valid whole number." : $"Please enter a number between {min} and {max}.");
        }
    }

    public static int? ReadOptionalInt(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (Enter = keep): ");
            var s = ReadLine()?.Trim();
            if (string.IsNullOrEmpty(s)) return null;
            if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v)) return v;
            Error("Please enter a valid whole number.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            var s = ReadLine()?.Trim().Replace(',', '.');
            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var v) && v > 0) return v;
            Error("Please enter a positive number (e.g. 18.50).");
        }
    }

    public static DateTime ReadDateTime(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (yyyy-MM-dd HH:mm): ");
            if (DateTime.TryParseExact(ReadLine()?.Trim(), "yyyy-MM-dd HH:mm",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var v)) return v;
            Error("Invalid date/time. Example: 2026-08-10 19:30");
        }
    }

    public static DateTime? ReadOptionalDate(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (yyyy-MM-dd, Enter = any): ");
            var s = ReadLine()?.Trim();
            if (string.IsNullOrEmpty(s)) return null;
            if (DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var v)) return v;
            Error("Invalid date. Example: 2026-08-10");
        }
    }

    public static bool Confirm(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (y/n): ");
            var s = ReadLine()?.Trim().ToLowerInvariant();
            if (s is "y" or "yes") return true;
            if (s is "n" or "no") return false;
            Error("Please answer y or n.");
        }
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press Enter to continue...");
        ReadLine();
    }

    private static string ReadLine() => Console.ReadLine() ?? throw new EndOfStreamException();

    public static string Cut(string text, int max) => text.Length <= max ? text : text[..max];

    public static void Safe(Action action, ILogger log)
    {
        try { action(); }
        catch (EndOfStreamException) { throw; }
        catch (CinemaException ex) { Error("✗ " + ex.Message); }
        catch (Exception ex)
        {
            log.Error("Unexpected error.", ex);
            Error("✗ Something went wrong. Details were written to the log file.");
        }
    }
}
