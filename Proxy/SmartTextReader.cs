namespace Proxy;

public class SmartTextReader : ITextReader
{
    public char[][] ReadFile(string filePath)
    {
        var lines = File.ReadAllLines(filePath);
        var result = new char[lines.Length][];

        for (var i = 0; i < lines.Length; i++)
        {
            result[i] = lines[i].ToCharArray();
        }

        return result;
    }
}