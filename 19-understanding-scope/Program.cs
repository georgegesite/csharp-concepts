// Top-level scope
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
        int blockCount = 5;
        Console.WriteLine(blockCount);
    }

    // blockCount is not accessible here - out of scope
}

ExampleMethod();
