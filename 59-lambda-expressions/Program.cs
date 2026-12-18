// A lambda is an inline function. In n => n * 2, n is the input and n * 2 is the output. Select
// applies that function to each element when the result is enumerated.

int[] numbers = { 1, 2, 3 };
var doubled = numbers.Select(n => n * 2);
Console.WriteLine(string.Join(", ", doubled)); // Output: 2, 4, 6
