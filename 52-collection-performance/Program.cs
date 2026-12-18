// Match the collection to the operation. Dictionary hashes a key for a lookup that is typically
// O(1). Finding a value by scanning an unsorted list takes O(n) in the worst case.

Dictionary<int, string> map = new Dictionary<int, string> { [1] = "One" };
Console.WriteLine($"Value: {map[1]}"); // O(1) lookup

// The same key lookup works regardless of the value type. Searching for a value without its key
// can still require a scan.
Dictionary<int, int> keyValuePairs = new Dictionary<int, int>();
