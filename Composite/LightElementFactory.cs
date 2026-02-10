namespace Composite;

public static class LightElementFactory
{
    private static readonly Dictionary<string, LightElementDefinition> Cache = new();

    public static LightElementDefinition GetDefinition(string tagName, string displayType, string closingType, List<string> cssClasses)
    {
        // Create a unique key for the cache
        var key = $"{tagName}|{displayType}|{closingType}|{string.Join(",", cssClasses)}";

        if (Cache.TryGetValue(key, out var value)) return value;
        value = new LightElementDefinition(tagName, displayType, closingType, cssClasses);
        Cache[key] = value;

        return value;
    }
}