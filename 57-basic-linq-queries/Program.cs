int[] numbers = { 3, 1, 4, 1, 5 };
var result = numbers.Where(n => n > 2).OrderBy(n => n);
Console.WriteLine(string.Join(", ", result)); // Output: 3, 4, 5
