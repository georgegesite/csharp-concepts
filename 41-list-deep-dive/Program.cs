List<int> scores = new List<int> { 85, 92, 78 };
Console.WriteLine($"Original: {string.Join(", ", scores)}");

// Sort and Reverse change the list in place. Here Sort arranges scores in ascending order and
// Reverse then flips that order.
scores.Sort();
Console.WriteLine($"Sorted: {string.Join(", ", scores)}");

scores.Reverse();
Console.WriteLine($"Reversed: {string.Join(", ", scores)}");

// Where filters and Select transforms. The query runs when string.Join enumerates it and leaves
// the source scores as they were.
var highScores = scores
    .Where(s => s >= 90)
    .Select(s => s + 5);
Console.WriteLine($"High scores (+5): {string.Join(", ", highScores)}");

List<int> newScores = new List<int> { 60, 50 };
// AddRange appends every item from another sequence to the current list.
scores.AddRange(newScores);
Console.WriteLine($"After AddRange: {string.Join(", ", scores)}");
