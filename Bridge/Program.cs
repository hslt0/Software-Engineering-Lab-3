using Bridge;

Console.WriteLine("--- Graphic Editor Bridge Pattern ---");

// 1. Vector Rendering
IRenderer vectorRenderer = new VectorRenderer();

Shape circle = new Circle(vectorRenderer);
circle.Draw();

Shape square = new Square(vectorRenderer);
square.Draw();

Shape triangle = new Triangle(vectorRenderer);
triangle.Draw();

Console.WriteLine();

// 2. Raster Rendering
IRenderer rasterRenderer = new RasterRenderer();

Shape rasterCircle = new Circle(rasterRenderer);
rasterCircle.Draw();

Shape rasterSquare = new Square(rasterRenderer);
rasterSquare.Draw();

Shape rasterTriangle = new Triangle(rasterRenderer);
rasterTriangle.Draw();