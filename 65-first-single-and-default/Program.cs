int[] numbers = { 1, 2, 3 };
var first = numbers.FirstOrDefault(n => n > 2);
Console.WriteLine($"First > 2: {first}");
