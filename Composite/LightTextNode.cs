namespace Composite;

public class LightTextNode(string text) : LightNode
{
    public override string OuterHTML => text;
    public override string InnerHTML => text;
}