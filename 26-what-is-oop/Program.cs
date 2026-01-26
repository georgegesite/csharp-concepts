Car car = new Car { Color = "Red" };
car.Drive();

class Car
{
    public string Color { get; set; } = "";
    public void Drive() => Console.WriteLine("Driving!");
}
