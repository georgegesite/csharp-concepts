// Unit testing example (conceptual - use NUnit/xUnit in real projects)
var calc = new Calculator();
int result = calc.Add(2, 3);
Console.WriteLine($"2 + 3 = {result}");
Console.WriteLine($"Test passed: {result == 5}");

class Calculator
{
    public int Add(int a, int b) => a + b;
}
