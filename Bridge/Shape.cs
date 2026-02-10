namespace Bridge;

public abstract class Shape(IRenderer renderer)
{
    protected IRenderer _renderer = renderer;

    public abstract void Draw();
}