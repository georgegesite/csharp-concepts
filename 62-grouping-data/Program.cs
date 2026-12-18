// GroupBy collects elements with the same key. The selector n => n uses each number as its own
// key. Each group has a Key and can be counted or enumerated. The group with key 2 has two
// members.

int[] numbers = { 1, 2, 2, 3 };
var groups = numbers.GroupBy(n => n);
foreach (var group in groups)
    Console.WriteLine($"Number {group.Key}: {group.Count()} times");
