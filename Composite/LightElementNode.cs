using System.Text;

namespace Composite;

public class LightElementNode(string tagName, string displayType, string closingType, List<string> cssClasses)
    : LightNode
{
    private string _displayType = displayType; // "block" or "inline"

    // "single" or "paired"
    private readonly List<LightNode> _children = new();

    public void AddChild(LightNode node)
    {
        _children.Add(node);
    }

    public override string InnerHTML
    {
        get
        {
            StringBuilder sb = new StringBuilder();
            foreach (var child in _children)
            {
                sb.Append(child.OuterHTML);
            }
            return sb.ToString();
        }
    }

    public override string OuterHTML
    {
        get
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"<{tagName}");

            if (cssClasses.Count > 0)
            {
                sb.Append($" class=\"{string.Join(" ", cssClasses)}\"");
            }

            if (closingType == "single")
            {
                sb.Append(" />");
            }
            else
            {
                sb.Append(">");
                sb.Append(InnerHTML);
                sb.Append($"</{tagName}>");
            }

            return sb.ToString();
        }
    }
}