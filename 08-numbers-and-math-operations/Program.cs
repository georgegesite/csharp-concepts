// Operator behavior depends on the operand types. Here 10 / 3 evaluates to 3 because both
// operands are integers, and 10 % 3 gives the remainder 1.

int a = 10, b = 3;
Console.WriteLine($"Addition: {a + b}");
Console.WriteLine($"Integer division: {a / b}");
// Casting a to double before division makes the result fractional. F2 displays it to two decimal
// places.
Console.WriteLine($"Decimal division: {(double)a / b:F2}");
Console.WriteLine($"Remainder: {a % b}");

// Math groups reusable static methods. Call them on Math directly without creating an object.
Console.WriteLine($"Square root of 16: {Math.Sqrt(16)}");
Console.WriteLine($"2 to the power of 8: {Math.Pow(2, 8)}");
Console.WriteLine($"Round 3.7: {Math.Round(3.7)}");
