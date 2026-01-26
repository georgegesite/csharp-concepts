Circle circle = new Circle { Radius = 5 };
Console.WriteLine($"Area: {circle.GetArea()}");

abstract class Shape
{
    public abstract double GetArea();
}

class Circle : Shape
{
    public double Radius { get; set; }
    public override double GetArea() => Math.PI * Radius * Radius;
}
