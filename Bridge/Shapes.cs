namespace Bridge;

public class Circle(IRenderer renderer) : Shape(renderer)
{
    public override void Draw()
    {
        _renderer.Render("Circle");
    }
}

public class Square(IRenderer renderer) : Shape(renderer)
{
    public override void Draw()
    {
        _renderer.Render("Square");
    }
}

public class Triangle(IRenderer renderer) : Shape(renderer)
{
    public override void Draw()
    {
        _renderer.Render("Triangle");
    }
}