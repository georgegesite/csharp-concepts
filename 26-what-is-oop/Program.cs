// Object-oriented code groups state and behavior. A Car object stores a Color and exposes a Drive
// operation. The class defines those members, and new creates one instance.

Car car = new Car { Color = "Red" };
car.Drive();

class Car
{
    public string Color { get; set; } = "";
    public void Drive() => Console.WriteLine("Driving!");
}
