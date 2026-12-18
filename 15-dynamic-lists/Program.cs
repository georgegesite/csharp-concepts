// List<int> stores integers and can grow. Add appends to the end, while Insert shifts the
// elements at and after the given zero-based index. After both calls the list is [1, 10, 2, 3,
// 4].

List<int> numbers = new() { 1, 2, 3 };
numbers.Add(4);
numbers.Insert(1, 10); // Insert 10 at index 1
Console.WriteLine($"First: {numbers[0]}, Count: {numbers.Count}");
Console.WriteLine($"Contains 2: {numbers.Contains(2)}");
