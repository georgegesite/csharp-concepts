// A collection initializer fills the collection as it is created. For this List<int>, the
// compiler uses an Add call for each value inside the braces.

List<int> numbers = new List<int> { 1, 2, 3 };
Console.WriteLine(string.Join(", ", numbers));
