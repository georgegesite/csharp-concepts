int[] numbers = { 1, 2, 3, 4, 5 };
var page = numbers.Skip(2).Take(2);
Console.WriteLine(string.Join(", ", page));
