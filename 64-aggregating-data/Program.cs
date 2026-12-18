// Aggregates reduce many items to one value. Sum adds the integers to get 15. Average divides the
// total by the count and returns a double, 3 here. Average on an empty int sequence throws.

int[] numbers = { 1, 2, 3, 4, 5 };
Console.WriteLine($"Sum: {numbers.Sum()}, Avg: {numbers.Average()}");
