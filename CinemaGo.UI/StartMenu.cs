using static CinemaGo.UI.ConsoleHelper;

namespace CinemaGo.UI;

public class StartMenu
{
    private readonly CinemaSystem _system;
    private readonly ILogger _log;

    public StartMenu(CinemaSystem system, ILogger log)
    {
        _system = system;
        _log = log;
    }

    public void Run()
    {
        try
        {
            while (true)
            {
                Title("CinemaGo — Cinema Ticket Booking");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register");
                Console.WriteLine("0. Exit");

                switch (ReadInt("Choose", 0, 2))
                {
                    case 1: Safe(LoginAndOpenMenu, _log); break;
                    case 2: Safe(Register, _log); break;
                    case 0: return;
                }
            }
        }
        catch (EndOfStreamException) { }
    }

    private void LoginAndOpenMenu()
    {
        var user = Login();
        if (user == null) return;

        if (user.Role == UserRole.Admin) new AdminMenu(_system, _log).Run(user);
        else new CustomerMenu(_system, _log).Run(user);
    }

    private User? Login()
    {
        Title("Login");
        var username = ReadString("Username");
        var password = ReadPassword("Password");
        var user = _system.Login(username, password);

        if (_system.RequiresAdminKey(user))
        {
            Info("Administrator access requires the admin key.");
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    _system.VerifyAdminKey(user, ReadPassword("Admin key"));
                    break;
                }
                catch (CinemaException ex)
                {
                    Error("✗ " + ex.Message);
                    if (attempt >= 3) { Error("Too many wrong keys. Access denied."); return null; }
                }
            }
        }

        Success($"Welcome, {user.Username}! ({user.Role})");
        return user;
    }

    private void Register()
    {
        Title("Registration");
        var username = ReadString("Username");
        var email = ReadString("Email");
        var password = ReadPassword("Password");

        var pending = _system.BeginRegistration(username, password, email);
        Info($"A 6-digit verification code was sent to {email}. It is valid for {(int)PendingRegistration.Lifetime.TotalMinutes} minutes.");

        while (true)
        {
            var input = ReadString("Enter the code (r = send again, 0 = cancel)");
            if (input == "0") { Info("Registration cancelled."); return; }
            if (input.Equals("r", StringComparison.OrdinalIgnoreCase))
            {
                _system.ResendCode(pending);
                Info("A new code was sent.");
                continue;
            }

            try
            {
                var user = _system.ConfirmRegistration(pending, input);
                Success($"✓ Email verified. Registered successfully. Your ID: {user.Id}. You can log in now.");
                return;
            }
            catch (CinemaException ex)
            {
                Error("✗ " + ex.Message);
                if (pending.AttemptsLeft <= 0) return;
            }
        }
    }
}
