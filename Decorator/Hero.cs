namespace Decorator;

public abstract class Hero(string name)
{
    public string Name { get; protected set; } = name;

    public abstract string GetDescription();
    public abstract int GetPower();
}