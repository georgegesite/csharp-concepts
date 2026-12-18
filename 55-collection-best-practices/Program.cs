// Capacity is how many items the list can currently hold before resizing. Count is how many are
// present. Reserving space for 10 can reduce resizing if you expect about 10 items. Only 3 have
// been added here.

List<int> numbers = new List<int>(10) { 1, 2, 3 }; // Pre-set capacity
Console.WriteLine(numbers.Count); // Output: 3
