// An interface describes what a type can do. Typing the variable as IDrawable lets the caller use
// Draw with any object that implements the interface. This example supplies a Circle.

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
