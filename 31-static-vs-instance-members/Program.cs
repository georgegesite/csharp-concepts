// An instance member is called on an object, as in c1.Increment(). A static member belongs to the
// type, so Counter.Count is shared by all Counter instances. Incrementing from a second Counter
// would change that same count.

Counter c1 = new Counter();
c1.Increment();
Console.WriteLine(Counter.Count); // You can call Count member directly from the Counter Class

class Counter
{
    public static int Count { get; set; }
    public void Increment() => Count++;
}
