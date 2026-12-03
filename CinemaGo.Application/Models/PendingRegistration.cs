namespace CinemaGo.Application;

public class PendingRegistration
{
    public const int MaxAttempts = 3;
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    public string Username { get; }
    public string Password { get; }
    public string Email { get; }
    public string Code { get; internal set; } = "";
    public DateTime ExpiresAt { get; internal set; }
    public int AttemptsLeft { get; internal set; } = MaxAttempts;
    public bool IsExpired => DateTime.Now > ExpiresAt;

    public PendingRegistration(string username, string password, string email)
    {
        Username = username;
        Password = password;
        Email = email;
    }
}
