// Method that returns a value
static int Add(int a, int b)
{
    return a + b;
}

static string GetGreeting(string name)
{
    return $"Hello, {name}!";
}

int result = Add(10, 5);
string message = GetGreeting("Alice");

Console.WriteLine($"Sum: {result}");
Console.WriteLine(message);
