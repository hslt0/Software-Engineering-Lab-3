namespace Adapter;

public class FileWriter(string path, bool append = true) : IDisposable
{
    private readonly StreamWriter _writer = new(path, append) { AutoFlush = true };

    public void Write(string message)
    {
        _writer.Write(message);
    }

    public void WriteLine(string message)
    {
        _writer.WriteLine(message);
    }

    public void Dispose()
    {
        _writer.Dispose();
    }
}