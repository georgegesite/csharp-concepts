int[] numbers = { 1, 2, 3, 4, 5 };
var evens = from n in numbers where n % 2 == 0 select n;
Console.WriteLine(string.Join(", ", evens)); // Output: 2, 4
