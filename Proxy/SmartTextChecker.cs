namespace Proxy;

public class SmartTextChecker(SmartTextReader reader) : ITextReader
{
    public char[][] ReadFile(string filePath)
    {
        Console.WriteLine($"Opening file: {filePath}");
        
        var content = reader.ReadFile(filePath);
        
        Console.WriteLine("File read successfully.");
        
        var totalLines = content.Length;
        var totalChars = content.Sum(line => line.Length);

        Console.WriteLine($"Total lines: {totalLines}");
        Console.WriteLine($"Total characters: {totalChars}");
        Console.WriteLine($"Closing file: {filePath}");

        return content;
    }
}