// An abstract class represents a shared base type. A caller creates a concrete Circle, which
// supplies the area formula required by Shape.

Circle circle = new Circle { Radius = 5 };
Console.WriteLine($"Area: {circle.GetArea()}");

// You cannot create a Shape directly. The abstract GetArea declaration has no method body, so a
// concrete subclass must provide an override.
abstract class Shape
{
    public abstract double GetArea();
}

class Circle : Shape
{
    public double Radius { get; set; }
    public override double GetArea() => Math.PI * Radius * Radius;
}
