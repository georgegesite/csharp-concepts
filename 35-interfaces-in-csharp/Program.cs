IDrawable circle = new Circle();
circle.Draw();

interface IDrawable
{
    void Draw();
}

class Circle : IDrawable
{
    public void Draw() => Console.WriteLine("Drawing Circle");
}
