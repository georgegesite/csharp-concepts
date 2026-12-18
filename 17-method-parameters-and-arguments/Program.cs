// Method with single parameter
// A parameter is a named input in the declaration. An argument is the value supplied at the call
// site. In Greet("Alice"), name is the parameter and "Alice" is the argument.
static void Greet(string name)
{
    Console.WriteLine($"Hello, {name}!");
}

// Method with multiple parameters
static void Add(int first, int second)
{
    Console.WriteLine($"{first} + {second} = {first + second}");
}

// Calling the methods
Greet("Alice");
Greet("Bob");
// Positional arguments bind in order. Here first receives 5 and second receives 3.
Add(5, 3);
Add(10, 20);
