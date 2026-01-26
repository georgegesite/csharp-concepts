int[] numbers = { 1, 2, 3 };
var doubled = numbers.Select(n => n * 2);
Console.WriteLine(string.Join(", ", doubled)); // Output: 2, 4, 6
