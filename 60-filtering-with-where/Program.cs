// Where takes a predicate, a function that returns true or false. n > 3 keeps 4 and 5 in their
// original order. Where runs as the result is enumerated.

int[] numbers = { 1, 2, 3, 4, 5 };
var high = numbers.Where(n => n > 3);
Console.WriteLine(string.Join(", ", high)); // Output: 4, 5
