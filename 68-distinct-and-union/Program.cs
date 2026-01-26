int[] list1 = { 1, 2, 2 };
int[] list2 = { 2, 3 };
var result = list1.Union(list2);
Console.WriteLine(string.Join(", ", result));
