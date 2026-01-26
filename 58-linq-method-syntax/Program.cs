int[] numbers = { 1, 2, 3, 4, 5 };
var result = numbers.Where(n => n % 2 == 0).Select(n => n * 2);
Console.WriteLine(string.Join(", ", result)); // Output: 4, 8
