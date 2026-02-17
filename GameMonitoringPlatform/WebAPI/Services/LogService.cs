using WebAPI.Models;

namespace WebAPI.Services;

public class LogService
{
    private readonly GamePlatformDbContext _db;
    public LogService(GamePlatformDbContext db) => _db = db;

    public void Info(string message) => Write("Info", message);
    public void Warn(string message) => Write("WARN", message);
    public void Error(string message) => Write("Error", message);

    private void Write(string level, string message)
    {
        _db.Logs.Add(new Log { Level = level, Message = message });
        _db.SaveChanges();
    }
}
