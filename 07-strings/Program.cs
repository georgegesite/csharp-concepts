// Strings are immutable. Trim and the case-conversion methods return results without changing
// name. The quotes in the output make the spaces visible, and Length includes them.

string name = "  Alice  ";
Console.WriteLine($"Original: '{name}'");
Console.WriteLine($"Length: {name.Length}");
Console.WriteLine($"Trimmed: '{name.Trim()}'");
Console.WriteLine($"Upper: {name.ToUpper()}");
Console.WriteLine($"Lower: {name.ToLower()}");
Console.WriteLine($"Contains 'ice': {name.Contains("ice")}");

// String interpolation
// The expression before : is evaluated first. F2 formats the result with two decimal places for
// display.
double price = 19.99;
Console.WriteLine($"Total with tax: {price * 1.08:F2}");
