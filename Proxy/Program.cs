using Proxy;

Console.WriteLine("--- Proxy Pattern Example ---");

// Create a test file if it doesn't exist (though I just created it)
const string testFile = "test.txt";
const string restrictedFile = "admin_secrets.txt";

if (!File.Exists(testFile))
{
    File.WriteAllText(testFile, "Line 1\nLine 2\nLine 3");
}

// 1. Direct usage
Console.WriteLine("\n1. Direct SmartTextReader:");
var reader = new SmartTextReader();
var content = reader.ReadFile(testFile);
PrintContent(content);

// 2. Logging Proxy
Console.WriteLine("\n2. SmartTextChecker (Logging Proxy):");
var checker = new SmartTextChecker(reader);
checker.ReadFile(testFile);

// 3. Access Control Proxy
Console.WriteLine("\n3. SmartTextReaderLocker (Access Control Proxy):");
// Deny access to files containing "admin"
var locker = new SmartTextReaderLocker(reader, "admin");

Console.WriteLine("Attempting to read normal file:");
locker.ReadFile(testFile);

Console.WriteLine("Attempting to read restricted file (simulated path):");
locker.ReadFile(restrictedFile);

return;

void PrintContent(char[][] chars)
{
    Console.WriteLine("Content preview:");
    foreach (var line in chars)
    {
        Console.WriteLine(new string(line));
    }
}