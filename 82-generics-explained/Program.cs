// Generics let one definition work with different types while retaining compile-time checks.
// Choosing Box<int> makes Value an int, so the assignment of 42 is checked without a cast.

Box<int> box = new Box<int> { Value = 42 };
Console.WriteLine(box.Value);

class Box<T>
{
    // default supplies the default value of T. The ! suppresses nullable warnings about that
    // initializer. It does not create an object or change the runtime value.
    public T Value { get; set; } = default!;
}
