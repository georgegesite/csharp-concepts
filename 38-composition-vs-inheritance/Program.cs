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
