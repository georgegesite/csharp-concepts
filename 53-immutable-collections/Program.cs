using System.Collections.Immutable;

var list = ImmutableList.Create<int>(1, 2, 3);
var newList = list.Add(4);
Console.WriteLine($"Original: {list.Count}, New: {newList.Count}");
