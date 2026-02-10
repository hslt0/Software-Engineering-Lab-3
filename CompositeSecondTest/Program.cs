using Composite;

Console.WriteLine("LightHTML Book Parser");

const string filePath = @"C:\Users\Work\RiderProjects\SELab3\CompositeSecondTest\pg1513.txt";
if (!File.Exists(filePath))
{
    Console.WriteLine("File not found!");
    return;
}

var lines = File.ReadAllLines(filePath);
var root = new LightElementNode("div", "block", "paired", new List<string>());

var memoryBefore = GC.GetTotalMemory(true);

for (var i = 0; i < lines.Length; i++)
{
    var line = lines[i];
    
    if (string.IsNullOrEmpty(line)) continue;

    LightElementNode node;
    
    if (i == 0)
    {
        // a. First line -> <h1>
        node = new LightElementNode("h1", "block", "paired", new List<string>());
    }
    else if (line.Length < 20)
    {
        // b. < 20 chars -> <h2>
        node = new LightElementNode("h2", "block", "paired", new List<string>());
    }
    else if (line.StartsWith(" "))
    {
        // c. Starts with space -> <blockquote>
        node = new LightElementNode("blockquote", "block", "paired", new List<string>());
    }
    else
    {
        // d. Else -> <p>
        node = new LightElementNode("p", "block", "paired", new List<string>());
    }

    node.AddChild(new LightTextNode(line));
    root.AddChild(node);
}

var memoryAfter = GC.GetTotalMemory(true);

Console.WriteLine($"Tree built. Root has {lines.Length} (processed) children."); // Approximation
Console.WriteLine($"Memory used by tree: {memoryAfter - memoryBefore} bytes");

Console.WriteLine("\n--- HTML Preview (First 500 chars) ---");
var html = root.OuterHTML;
Console.WriteLine(html.AsSpan(0, Math.Min(500, html.Length)));

// Write to file to verify full output
File.WriteAllText("output.html", html);
Console.WriteLine("\nFull output written to output.html");