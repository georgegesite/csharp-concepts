// Distinct removes duplicates within one sequence. Union combines two sequences and returns each
// distinct value once. Here the extra occurrences of 2 disappear, leaving 1, 2, 3.

int[] list1 = { 1, 2, 2 };
int[] list2 = { 2, 3 };
var result = list1.Union(list2);
Console.WriteLine(string.Join(", ", result));
