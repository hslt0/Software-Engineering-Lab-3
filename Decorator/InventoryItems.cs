namespace Decorator;

public class Weapon(Hero hero) : InventoryDecorator(hero)
{
    public override string GetDescription()
    {
        return $"{Hero.GetDescription()} + Weapon";
    }

    public override int GetPower()
    {
        return Hero.GetPower() + 20;
    }
}

public class Armor(Hero hero) : InventoryDecorator(hero)
{
    public override string GetDescription()
    {
        return $"{Hero.GetDescription()} + Armor";
    }

    public override int GetPower()
    {
        return Hero.GetPower() + 10;
    }
}

public class Artifact(Hero hero) : InventoryDecorator(hero)
{
    public override string GetDescription()
    {
        return $"{Hero.GetDescription()} + Artifact";
    }

    public override int GetPower()
    {
        return Hero.GetPower() + 50;
    }
}