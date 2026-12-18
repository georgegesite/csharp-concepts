// Select projects each element into one result. Here it changes a sequence of integers into a
// sequence of strings. The unchanged text in the output hides the change of type.

int[] numbers = { 1, 2, 3 };
var strings = numbers.Select(n => n.ToString());
Console.WriteLine(string.Join(", ", strings));
