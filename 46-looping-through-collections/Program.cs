// foreach visits each item in the list in order without an index. Here var is inferred as string,
// and name holds the current item on each pass.

List<string> names = new List<string> { "Alice", "Bob" };
foreach (var name in names)
{
    Console.WriteLine(name);
}
// This line runs once after foreach finishes.
Console.WriteLine("This is how you write lines in C#");
