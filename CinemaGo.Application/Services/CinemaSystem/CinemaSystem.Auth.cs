using System.Security.Cryptography;
using System.Text;

namespace CinemaGo.Application;

public partial class CinemaSystem
{
    public PendingRegistration BeginRegistration(string username, string password, string email)
    {
        username = Validation.NotEmpty(username, "Username");
        password = Validation.NotEmpty(password, "Password");
        email = Validation.Email(email);
        EnsureUnique(username, email);

        var pending = new PendingRegistration(username, password, email);
        SendCode(pending);
        return pending;
    }

    public void ResendCode(PendingRegistration pending) => SendCode(pending);

    public Customer ConfirmRegistration(PendingRegistration pending, string code)
    {
        if (pending.AttemptsLeft <= 0)
            throw new CinemaException("Too many wrong attempts. Please start the registration again.");
        if (pending.IsExpired)
            throw new CinemaException("The code has expired. Enter 'r' to receive a new one.");

        if (code.Trim() != pending.Code)
        {
            pending.AttemptsLeft--;
            _log.Warning($"Wrong verification code for '{pending.Username}'. Attempts left: {pending.AttemptsLeft}.");
            throw new CinemaException(pending.AttemptsLeft > 0
                ? $"Wrong code. Attempts left: {pending.AttemptsLeft}."
                : "Wrong code. No attempts left, please start the registration again.");
        }

        try
        {
            EnsureUnique(pending.Username, pending.Email);
            int nextId = _users.Where(u => u is Customer).Select(u => u.Id).DefaultIfEmpty(1000).Max() + 1;
            var customer = new Customer(nextId, pending.Username, pending.Password, pending.Email);
            _users.Add(customer);
            _files.SaveUsers(_users);
            _log.Info($"Registration: user '{customer.Username}' (ID {nextId}) created, email verified.");
            return customer;
        }
        catch (CinemaException)
        {
            pending.AttemptsLeft = 0;
            throw;
        }
    }

    private void SendCode(PendingRegistration pending)
    {
        pending.Code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        pending.ExpiresAt = DateTime.Now + PendingRegistration.Lifetime;
        pending.AttemptsLeft = PendingRegistration.MaxAttempts;

        var (subject, body) = EmailTemplates.VerificationCode(
            pending.Username, pending.Code, (int)PendingRegistration.Lifetime.TotalMinutes);

        if (!_email.Send(pending.Email, subject, body))
            throw new CinemaException(
                "The verification email could not be sent. Check the email address and the SMTP settings (Data/smtp.json).");

        _log.Info($"Verification code sent to {pending.Email} for '{pending.Username}'.");
    }

    private void EnsureUnique(string username, string email)
    {
        if (_users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            throw new CinemaException("This username is already taken.");
        if (_users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            throw new CinemaException("This email is already registered.");
    }

    public User Login(string username, string password)
    {
        var user = _users.FirstOrDefault(u => u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));

        if (user == null || password.Length == 0 || !user.CheckPassword(password))
        {
            _log.Warning($"Authorization failed for username '{username}'.");
            throw new CinemaException("Invalid username or password.");
        }

        if (user is Admin) _log.Info($"Admin credentials accepted for '{user.Username}'. Admin key required.");
        else _log.Info($"Authorization: user '{user.Username}' ({user.Role}) logged in.");
        return user;
    }

    public bool RequiresAdminKey(User user) => user is Admin;

    public void VerifyAdminKey(User user, string key)
    {
        var expected = _files.ReadAdminKey();
        if (string.IsNullOrEmpty(expected))
        {
            _log.Error("admin.key is missing or empty: admin login is impossible until a key is set.");
            throw new CinemaException("Admin key is not configured (Data/admin.key).");
        }

        bool ok = CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(key.Trim())),
            SHA256.HashData(Encoding.UTF8.GetBytes(expected)));

        if (!ok)
        {
            _log.Warning($"Wrong admin key for '{user.Username}'.");
            throw new CinemaException("Wrong admin key.");
        }
        _log.Info($"Authorization: admin '{user.Username}' logged in with the admin key.");
    }

    public void Logout(User user) => _log.Info($"Logout: user '{user.Username}'.");
}
