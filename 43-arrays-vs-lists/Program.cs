// Arrays and lists both support zero-based indexing. The array stays at length 3. The list grows
// when Add appends a fourth element, and Count reports how many elements it currently holds.

int[] array = { 1, 2, 3 };
List<int> list = new List<int> { 1, 2, 3 };
list.Add(4);
Console.WriteLine($"Array: {array.Length}, List: {list.Count}");
Console.WriteLine($"Access Array 1st element {array[0]}");
