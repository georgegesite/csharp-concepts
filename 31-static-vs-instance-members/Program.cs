Counter c1 = new Counter();
c1.Increment();
Console.WriteLine(Counter.Count); // You can call Count member directly from the Counter Class

class Counter
{
    public static int Count { get; set; }
    public void Increment() => Count++;
}
