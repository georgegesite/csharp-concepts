// Top-level scope
// Scope determines where a name can be used. globalName is local to this top-level program. The
// non-static local function below can capture it.
string globalName = "Top-Level";

void ExampleMethod()
{
    // Method scope
    string localGreeting = "Hello from Method";

    Console.WriteLine(globalName);
    Console.WriteLine(localGreeting);

    if (true)
    {
        // Block scope
        // A variable declared inside these braces can be used within this block after its
        // declaration. The containing function's localGreeting is also visible here.
        int blockCount = 5;
        Console.WriteLine(blockCount);
    }

    // blockCount is not accessible here - out of scope
}

ExampleMethod();
