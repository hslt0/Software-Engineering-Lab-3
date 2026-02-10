namespace Adapter;

public class FileLoggerAdapter(FileWriter fileWriter) : ILogger
{
    public void Log(string message)
    {
        fileWriter.WriteLine($"[INFO]: {message}");
    }

    public void Error(string message)
    {
        fileWriter.WriteLine($"[ERROR]: {message}");
    }

    public void Warn(string message)
    {
        fileWriter.WriteLine($"[WARN]: {message}");
    }
}