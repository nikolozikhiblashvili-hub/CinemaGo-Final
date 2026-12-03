using System.Net.Mail;

namespace CinemaGo.Domain;

public class CinemaException : Exception
{
    public CinemaException(string message) : base(message) { }
}

public static class Validation
{
    public const char Separator = '|';

    public static string NotEmpty(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new CinemaException($"{field} must not be empty.");
        if (value.Contains(Separator))
            throw new CinemaException($"{field} must not contain the '{Separator}' character.");
        return value.Trim();
    }

    public static int Positive(int value, string field)
    {
        if (value <= 0) throw new CinemaException($"{field} must be greater than zero.");
        return value;
    }

    public static decimal Positive(decimal value, string field)
    {
        if (value <= 0) throw new CinemaException($"{field} must be greater than zero.");
        return value;
    }

    public static string Email(string? value)
    {
        var email = NotEmpty(value, "Email");
        if (!MailAddress.TryCreate(email, out var parsed) || parsed.Address != email)
            throw new CinemaException("Email format is invalid.");
        return email;
    }
}
