using System.Text;

namespace Composite;

public class LightElementNode(string tagName, string displayType, string closingType, List<string> cssClasses)
    : LightNode
{
    private readonly LightElementDefinition _definition = LightElementFactory.GetDefinition(tagName, displayType, closingType, cssClasses);
    private readonly List<LightNode> _children = [];

    public void AddChild(LightNode node)
    {
        _children.Add(node);
    }

    public override string InnerHTML
    {
        get
        {
            var sb = new StringBuilder();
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
            var sb = new StringBuilder();
            sb.Append($"<{_definition.TagName}");

            if (_definition.CssClasses.Count > 0)
            {
                sb.Append($" class=\"{string.Join(" ", _definition.CssClasses)}\"");
            }

            if (_definition.ClosingType == "single")
            {
                sb.Append(" />");
            }
            else
            {
                sb.Append('>');
                sb.Append(InnerHTML);
                sb.Append($"</{_definition.TagName}>");
            }

            return sb.ToString();
        }
    }
}