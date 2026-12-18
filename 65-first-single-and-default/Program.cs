// First returns the earliest match and throws if none exists. Single requires exactly one match
// and throws for none or multiple. The OrDefault versions return a default for no match, but
// SingleOrDefault still throws on multiple matches.

int[] numbers = { 1, 2, 3 };
// The first number above 2 is 3. With no match, FirstOrDefault returns default(int), which is 0.
var first = numbers.FirstOrDefault(n => n > 2);
Console.WriteLine($"First > 2: {first}");
