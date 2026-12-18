// Overloads have the same name with different parameter lists. At compile time, C# chooses an
// overload using the number and types of arguments. Changing only the return type cannot create a
// new overload.

Calculator calc = new Calculator();

// Calls the int version
int sum1 = calc.Add(5, 10);
Console.WriteLine(sum1); // Output: 15

// Calls the double version
double sum2 = calc.Add(2.5, 3.1);
Console.WriteLine(sum2); // Output: 5.6

// Calls the three-parameter version
int sum3 = calc.Add(1, 2, 3);
Console.WriteLine(sum3); // Output: 6

class Calculator
{
    public int Add(int a, int b)
        => a + b;

    public double Add(double a, double b)
        => a + b;

    public int Add(int a, int b, int c)
        => a + b + c;
}
