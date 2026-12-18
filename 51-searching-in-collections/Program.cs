// FirstOrDefault scans in order and stops at the first match. The two predicates find 3 and 1.
// With no match, the default for int is 0, which can also be a valid element.

List<int> numbers = new List<int> { 1, 2, 3 };
var found = numbers.FirstOrDefault(n => n > 2);
Console.WriteLine($"Found: {found}");

var number1 = numbers.FirstOrDefault(n => n == 1);
Console.WriteLine($"Nnumber 1: {number1}");
