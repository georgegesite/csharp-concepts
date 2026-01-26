List<int> scores = new List<int> { 85, 92, 78 };
Console.WriteLine($"Original: {string.Join(", ", scores)}");

scores.Sort();
Console.WriteLine($"Sorted: {string.Join(", ", scores)}");

scores.Reverse();
Console.WriteLine($"Reversed: {string.Join(", ", scores)}");

var highScores = scores
    .Where(s => s >= 90)
    .Select(s => s + 5);
Console.WriteLine($"High scores (+5): {string.Join(", ", highScores)}");

List<int> newScores = new List<int> { 60, 50 };
scores.AddRange(newScores);
Console.WriteLine($"After AddRange: {string.Join(", ", scores)}");
