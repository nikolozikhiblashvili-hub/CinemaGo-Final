using System.Net;
using System.Net.Mail;
using System.Text.Json;

namespace CinemaGo.Infrastructure;

public class SmtpSettings
{
    public bool Enabled { get; set; }
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string From { get; set; } = "";
}

public class EmailService : IEmailService
{
    private readonly SmtpSettings _settings;
    private readonly ILogger _log;

    public EmailService(string settingsPath, ILogger log)
    {
        _log = log;
        _settings = LoadSettings(settingsPath);
    }

    private SmtpSettings LoadSettings(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                File.WriteAllText(path, JsonSerializer.Serialize(new SmtpSettings(), new JsonSerializerOptions { WriteIndented = true }));
                _log.Warning($"smtp.json was created at {path}. Fill it in and set Enabled=true to send emails.");
                return new SmtpSettings();
            }
            return JsonSerializer.Deserialize<SmtpSettings>(File.ReadAllText(path)) ?? new SmtpSettings();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            _log.Error("SMTP settings could not be loaded.", ex);
            return new SmtpSettings();
        }
    }

    public bool Send(string toEmail, string subject, string body)
    {
        if (!_settings.Enabled)
        {
            _log.Warning($"SMTP is disabled. Email to {toEmail} ('{subject}') was not sent.");
            return false;
        }

        try
        {
            using var message = new MailMessage(
                string.IsNullOrWhiteSpace(_settings.From) ? _settings.Username : _settings.From,
                toEmail, subject, body);
            using var client = new SmtpClient(_settings.Host, _settings.Port)
            {
                EnableSsl = _settings.EnableSsl,
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                Timeout = 15000
            };
            client.Send(message);
            _log.Info($"Email sent to {toEmail}: '{subject}'.");
            return true;
        }
        catch (Exception ex)
        {
            _log.Error($"Email to {toEmail} failed.", ex);
            return false;
        }
    }
}
