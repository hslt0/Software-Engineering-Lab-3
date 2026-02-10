namespace Composite;

public class LightElementDefinition(string tagName, string displayType, string closingType, List<string> cssClasses)
{
    public string TagName { get; } = tagName;
    public string DisplayType { get; } = displayType;
    public string ClosingType { get; } = closingType;
    public List<string> CssClasses { get; } = cssClasses;
}