string name = "  Alice  ";
Console.WriteLine($"Original: '{name}'");
Console.WriteLine($"Length: {name.Length}");
Console.WriteLine($"Trimmed: '{name.Trim()}'");
Console.WriteLine($"Upper: {name.ToUpper()}");
Console.WriteLine($"Lower: {name.ToLower()}");
Console.WriteLine($"Contains 'ice': {name.Contains("ice")}");

// String interpolation
double price = 19.99;
Console.WriteLine($"Total with tax: {price * 1.08:F2}");
