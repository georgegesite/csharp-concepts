// Unit testing example (conceptual - use NUnit/xUnit in real projects)
// A unit test exercises a small behavior with a known expected result. Here you arrange a
// Calculator, act by calling Add(2, 3), and check that 5 comes back. A test framework would
// report a failed assertion automatically.
var calc = new Calculator();
int result = calc.Add(2, 3);
Console.WriteLine($"2 + 3 = {result}");
Console.WriteLine($"Test passed: {result == 5}");

class Calculator
{
    public int Add(int a, int b) => a + b;
}
