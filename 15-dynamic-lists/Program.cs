List<int> numbers = new() { 1, 2, 3 };
numbers.Add(4);
numbers.Insert(1, 10); // Insert 10 at index 1
Console.WriteLine($"First: {numbers[0]}, Count: {numbers.Count}");
Console.WriteLine($"Contains 2: {numbers.Contains(2)}");
