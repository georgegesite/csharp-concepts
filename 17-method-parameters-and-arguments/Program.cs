// Method with single parameter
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
Add(5, 3);
Add(10, 20);
