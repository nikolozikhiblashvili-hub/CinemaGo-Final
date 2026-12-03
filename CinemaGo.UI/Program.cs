using System.Text;
using CinemaGo.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var root = FindProjectFolder(AppContext.BaseDirectory) ?? AppContext.BaseDirectory;
var dataFolder = Path.Combine(root, "Data");

ILogger log = new Logger(Path.Combine(root, "Logs"));

try
{
    IFileManager files = new FileManager(dataFolder, log);
    IEmailService email = new EmailService(Path.Combine(dataFolder, "smtp.json"), log);
    var system = new CinemaSystem(files, email, log);

    log.Info("Application started.");
    new StartMenu(system, log).Run();
    log.Info("Application stopped.");
}
catch (Exception ex)
{
    log.Error("Fatal error during startup.", ex);
    Console.WriteLine("Fatal error: " + ex.Message);
    Console.WriteLine("See Logs/cinemago.log for details.");
}

static string? FindProjectFolder(string startFolder)
{
    var dir = new DirectoryInfo(startFolder);
    while (dir != null)
    {
        if (File.Exists(Path.Combine(dir.FullName, "CinemaGo.UI.csproj"))) return dir.FullName;
        dir = dir.Parent;
    }
    return null;
}
