// LINQ queries data in a sequence. For each number n, keep those with remainder zero after
// division by 2, then return n. string.Join enumerates the query to produce 2, 4.

int[] numbers = { 1, 2, 3, 4, 5 };
var evens = from n in numbers where n % 2 == 0 select n;
Console.WriteLine(string.Join(", ", evens)); // Output: 2, 4
