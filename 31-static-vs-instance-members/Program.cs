Counter c1 = new Counter();
c1.Increment();
Console.WriteLine(Counter.Count);

class Counter
{
    public static int Count { get; set; }
    public void Increment() => Count++;
}
