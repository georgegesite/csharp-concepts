int[] numbers = { 1, 2, 2, 3 };
var groups = numbers.GroupBy(n => n);
foreach (var group in groups)
    Console.WriteLine($"Number {group.Key}: {group.Count()} times");
