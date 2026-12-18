// A HashSet keeps one entry per distinct value. Adding the second 1 changes nothing, so Count is
// 2. Use Contains to test membership without relying on positions.

HashSet<int> numbers = new HashSet<int> { 1, 1, 2 };
Console.WriteLine($"Unique count: {numbers.Count}"); // Only 2
