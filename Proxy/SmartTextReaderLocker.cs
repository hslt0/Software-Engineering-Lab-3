using System.Text.RegularExpressions;

namespace Proxy;

public class SmartTextReaderLocker(ITextReader reader, string pattern) : ITextReader
{
    private readonly Regex _accessPattern = new(pattern);

    public char[][] ReadFile(string filePath)
    {
        if (!_accessPattern.IsMatch(filePath)) return reader.ReadFile(filePath);
        Console.WriteLine("Access denied!");
        return [];

    }
}