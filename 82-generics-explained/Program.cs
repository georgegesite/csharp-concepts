Box<int> box = new Box<int> { Value = 42 };
Console.WriteLine(box.Value);

class Box<T>
{
    public T Value { get; set; } = default!;
}
