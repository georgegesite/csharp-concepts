// Method that returns a value
// The type before the method name declares what comes back. return ends the call and sends that
// value to the caller.
static int Add(int a, int b)
{
    return a + b;
}

static string GetGreeting(string name)
{
    return $"Hello, {name}!";
}

// The caller can store a return value, print it, or pass it to another method. Add computes the
// sum and the caller decides how to use it.
int result = Add(10, 5);
string message = GetGreeting("Alice");

Console.WriteLine($"Sum: {result}");
Console.WriteLine(message);
