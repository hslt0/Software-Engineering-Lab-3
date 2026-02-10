namespace Decorator;

public abstract class InventoryDecorator(Hero hero) : Hero(hero.Name)
{
    protected readonly Hero Hero = hero;

    public override string GetDescription()
    {
        return Hero.GetDescription();
    }

    public override int GetPower()
    {
        return Hero.GetPower();
    }
}