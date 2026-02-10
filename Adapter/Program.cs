using Adapter;

// 1. Console Logger usage
ILogger consoleLogger = new Logger();
consoleLogger.Log("Console: App started");
consoleLogger.Warn("Console: Low memory");
consoleLogger.Error("Console: Connection failed");

// 2. File Logger usage via Adapter
using (var fileWriter = new FileWriter(@"C:\Users\Work\Documents\Test\log.txt"))
{
    ILogger fileLogger = new FileLoggerAdapter(fileWriter);

    fileLogger.Log("File: System initialized");
    fileLogger.Warn("File: Configuration missing");
    fileLogger.Error("File: Critical failure");
}

Console.WriteLine("\nWork finished. Check log.txt for results.");