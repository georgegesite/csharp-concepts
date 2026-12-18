// Read the pipeline left to right. Where keeps values above 2, then OrderBy sorts those values
// ascending. string.Join runs the query and displays 3, 4, 5.

int[] numbers = { 3, 1, 4, 1, 5 };
var result = numbers.Where(n => n > 2).OrderBy(n => n);
Console.WriteLine(string.Join(", ", result)); // Output: 3, 4, 5
