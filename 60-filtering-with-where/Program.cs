int[] numbers = { 1, 2, 3, 4, 5 };
var high = numbers.Where(n => n > 3);
Console.WriteLine(string.Join(", ", high)); // Output: 4, 5
