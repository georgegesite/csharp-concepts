// In LINQ method syntax, chain calls so each result feeds the next operation. Where keeps 2 and
// 4, then Select doubles those values. The original array stays as it was.

int[] numbers = { 1, 2, 3, 4, 5 };
var result = numbers.Where(n => n % 2 == 0).Select(n => n * 2);
Console.WriteLine(string.Join(", ", result)); // Output: 4, 8
