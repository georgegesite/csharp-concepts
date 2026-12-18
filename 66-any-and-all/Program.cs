// All checks that every item satisfies the predicate. Any checks that at least one does. Both
// stop as soon as the answer is known. On an empty sequence All is true and Any is false.

int[] numbers = { 1, 2, 3 };
bool allPositive = numbers.All(n => n > 0);
Console.WriteLine($"All positive: {allPositive}");
