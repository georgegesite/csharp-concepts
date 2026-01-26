int[] numbers = { 1, 2, 3 };
var strings = numbers.Select(n => n.ToString());
Console.WriteLine(string.Join(", ", strings));
