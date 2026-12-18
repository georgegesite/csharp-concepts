using System.Collections.Immutable;

// An immutable collection keeps its existing contents after every operation. Add returns a new
// list that can share internal structure with the original. The two counts below are 3 and 4.
var list = ImmutableList.Create<int>(1, 2, 3);
var newList = list.Add(4);
Console.WriteLine($"Original: {list.Count}, New: {newList.Count}");
