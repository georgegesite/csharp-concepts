// A deferred query repeats its work each time it is enumerated. ToList runs it now and stores the
// filtered results for reuse, trading memory for avoiding repeated work. This example enumerates
// the result once.

int[] numbers = { 1, 2, 3, 4, 5 };
var result = numbers.Where(n => n > 3).ToList(); // Materialize once
Console.WriteLine(string.Join(", ", result));
