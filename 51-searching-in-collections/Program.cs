List<int> numbers = new List<int> { 1, 2, 3 };
var found = numbers.FirstOrDefault(n => n > 2);
Console.WriteLine($"Found: {found}");
