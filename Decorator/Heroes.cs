namespace Decorator;

public class Warrior(string name) : Hero(name)
{
    public override string GetDescription()
    {
        return $"Warrior {Name}";
    }

    public override int GetPower()
    {
        return 100;
    }
}

public class Mage(string name) : Hero(name)
{
    public override string GetDescription()
    {
        return $"Mage {Name}";
    }

    public override int GetPower()
    {
        return 80;
    }
}

public class Palladin(string name) : Hero(name)
{
    public override string GetDescription()
    {
        return $"Palladin {Name}";
    }

    public override int GetPower()
    {
        return 120;
    }
}