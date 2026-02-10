namespace Adapter;

public class Logger : ILogger
{
    public void Log(string message)
    {
        PrintColored(message, ConsoleColor.Green);
    }

    public void Error(string message)
    {
        PrintColored(message, ConsoleColor.Red);
    }

    public void Warn(string message)
    {
        PrintColored(message, ConsoleColor.DarkYellow);
    }

    private void PrintColored(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}