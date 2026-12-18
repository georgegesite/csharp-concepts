// Composition models a has-a relationship. A Car has an Engine and delegates part of driving to
// it. Inheritance models an is-a relationship, like Dog inheriting from Animal.

Car car = new Car();
car.Drive();

class Engine
{
    public void Start() => Console.WriteLine("Engine Started");
}

class Car
{
    private Engine engine = new Engine();
    public void Drive() => engine.Start();
}
